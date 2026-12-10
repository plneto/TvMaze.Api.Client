using System.Net;
using TvMaze.Api.Client.Exceptions;
using TvMaze.Api.Client.Models.User;
using TvMaze.Api.Client.Tests.Fakes;
using Xunit;

namespace TvMaze.Api.Client.Tests.UserApi;

/// <summary>
/// Contract tests for how user API responses are read, using the shapes in the TVmaze user API spec, and for how
/// its status codes map to results (404 → null/false, 401/422 → exception with TVmaze's message, bulk 207/422 → per-item results).
/// </summary>
public class UserApiResponseTests
{
    private const string Unauthorized = """{"name":"Unauthorized","message":"Invalid username or API key","code":0,"status":401}""";

    private readonly FakeHttpMessageHandler _handler = new();
    private readonly ITvMazeUserClient _client;
    private readonly ITvMazeAuthClient _auth;

    public UserApiResponseTests()
    {
        _client = new TvMazeUserClient("jane", "key", new HttpClient(_handler));
        _auth = new TvMazeAuthClient(new HttpClient(_handler));
    }

    [Fact]
    public async Task MarkedEpisodes_AreMapped()
    {
        _handler.RespondWith(
            """[ { "episode_id": 4952, "marked_at": 1700000000, "type": 1, "_embedded": { "episode": { "id": 4952, "name": "Winter is Coming", "season": 1, "number": 1, "type": "regular" } } } ]""");

        var marked = Assert.Single(await _client.MarkedEpisodes.GetMarkedEpisodesAsync());

        Assert.Equal(4952, marked.EpisodeId);
        Assert.Equal(1700000000, marked.MarkedAt);
        Assert.Equal(MarkType.Acquired, marked.Type);
        Assert.Equal("Winter is Coming", marked.Embedded!.Episode!.Name);
    }

    [Fact]
    public async Task Follows_WithEmbeddedItems_AreMapped()
    {
        _handler
            .RespondWith("""[ { "show_id": 82, "_embedded": { "show": { "id": 82, "name": "Game of Thrones" } } } ]""")
            .RespondWith("""[ { "person_id": 1, "_embedded": { "person": { "id": 1, "name": "Mike Vogel" } } } ]""")
            .RespondWith("""[ { "network_id": 8, "_embedded": { "network": { "id": 8, "name": "HBO" } } } ]""")
            .RespondWith("""[ { "webchannel_id": 1, "_embedded": { "webchannel": { "id": 1, "name": "Netflix" } } } ]""");

        var show = Assert.Single(await _client.Follows.GetFollowedShowsAsync(embedShow: true));
        var person = Assert.Single(await _client.Follows.GetFollowedPeopleAsync(embedPerson: true));
        var network = Assert.Single(await _client.Follows.GetFollowedNetworksAsync(embedNetwork: true));
        var webChannel = Assert.Single(await _client.Follows.GetFollowedWebChannelsAsync(embedWebChannel: true));

        Assert.Equal((82, "Game of Thrones"), (show.ShowId, show.Embedded!.Show!.Name));
        Assert.Equal((1, "Mike Vogel"), (person.PersonId, person.Embedded!.Person!.Name));
        Assert.Equal((8, "HBO"), (network.NetworkId, network.Embedded!.Network!.Name));
        Assert.Equal((1, "Netflix"), (webChannel.WebChannelId, webChannel.Embedded!.WebChannel!.Name));
    }

    [Fact]
    public async Task TagsAndVotes_AreMapped()
    {
        _handler
            .RespondWith("""[ { "id": 5, "name": "Weekend" } ]""")
            .RespondWith("""[ { "show_id": 82, "_embedded": { "show": { "id": 82, "name": "Game of Thrones" } } } ]""")
            .RespondWith("""[ { "show_id": 82, "voted_at": 1700000001, "vote": 9 } ]""")
            .RespondWith("""[ { "episode_id": 4952, "voted_at": 1700000002, "vote": 10 } ]""");

        var tag = Assert.Single(await _client.Tags.GetTagsAsync());
        var tagged = Assert.Single(await _client.Tags.GetTaggedShowsAsync(5, embedShow: true));
        var showVote = Assert.Single(await _client.Votes.GetShowVotesAsync());
        var episodeVote = Assert.Single(await _client.Votes.GetEpisodeVotesAsync());

        Assert.Equal((5, "Weekend"), (tag.Id, tag.Name));
        Assert.Equal("Game of Thrones", tagged.Embedded!.Show!.Name);
        Assert.Equal((82, 1700000001L, 9), (showVote.ShowId, showVote.VotedAt, showVote.Vote));
        Assert.Equal((4952, 1700000002L, 10), (episodeVote.EpisodeId, episodeVote.VotedAt, episodeVote.Vote));
    }

    [Fact]
    public async Task NotFound_MeansNotMarkedFollowedOrVoted()
    {
        _handler.RespondWith("""{"name":"Not Found","message":"","code":0,"status":404}""", 404);

        Assert.Null(await _client.MarkedEpisodes.GetMarkedEpisodeAsync(1));
        Assert.Null(await _client.MarkedEpisodes.MarkEpisodeAsync(1, MarkType.Watched));
        Assert.False(await _client.MarkedEpisodes.UnmarkEpisodeAsync(1));
        Assert.Null(await _client.Follows.GetFollowedShowAsync(1));
        Assert.Null(await _client.Follows.FollowShowAsync(1));
        Assert.False(await _client.Follows.UnfollowShowAsync(1));
        Assert.Null(await _client.Tags.UpdateTagAsync(1, "x"));
        Assert.False(await _client.Tags.DeleteTagAsync(1));
        Assert.Empty(await _client.Tags.GetTaggedShowsAsync(1));
        Assert.Null(await _client.Tags.TagShowAsync(1, 1));
        Assert.Null(await _client.Votes.GetShowVoteAsync(1));
        Assert.False(await _client.Votes.RemoveEpisodeVoteAsync(1));
        Assert.Null(await _client.Scrobble.ScrobbleEpisodeAsync(1, MarkType.Watched));
    }

    [Fact]
    public async Task SuccessfulWrites_ReturnTheResult()
    {
        _handler
            .RespondWith("""{ "show_id": 82 }""")
            .RespondWith(string.Empty)
            .RespondWith("""{ "show_id": 82, "voted_at": 1700000001, "vote": 7 }""");

        Assert.Equal(82, (await _client.Follows.FollowShowAsync(82))!.ShowId);
        Assert.True(await _client.Follows.UnfollowShowAsync(82));
        Assert.Equal(7, (await _client.Votes.VoteForShowAsync(82, 7))!.Vote);
    }

    [Fact]
    public async Task InvalidCredentials_ThrowWithTvMazeMessage()
    {
        _handler.RespondWith(Unauthorized, 401);

        var ex = await Assert.ThrowsAsync<UnexpectedResponseStatusException>(() => _client.Tags.GetTagsAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, ex.HttpResponseStatusCode);
        Assert.Contains("Invalid username or API key", ex.Message);
        Assert.Equal(Unauthorized, ex.ResponseBody);
    }

    [Fact]
    public async Task InvalidInput_ThrowsWithValidationErrors()
    {
        _handler.RespondWith("""[{"field":"vote","message":"Vote must be no greater than 10."}]""", 422);

        var ex = await Assert.ThrowsAsync<UnexpectedResponseStatusException>(() => _client.Votes.VoteForEpisodeAsync(1, 10));

        Assert.Equal((HttpStatusCode)422, ex.HttpResponseStatusCode);
        Assert.Contains("Vote must be no greater than 10.", ex.ResponseBody);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(207)]
    [InlineData(422)]
    public async Task BulkScrobble_ReturnsPerItemResults(int status)
    {
        _handler.RespondWith(
            """
            [
              { "code": 200, "result": { "episode_id": 1, "marked_at": 0, "type": 0 } },
              { "code": 404, "message": "Episode not found", "input": { "episode_id": 999999999, "type": 0 } },
              { "code": 422, "message": "Invalid input", "errors": { "type": ["Type is invalid."] } }
            ]
            """,
            status);

        var results = await _client.Scrobble.ScrobbleEpisodesAsync(
            [new EpisodeScrobble(1, MarkType.Watched), new EpisodeScrobble(999999999, MarkType.Watched), new EpisodeScrobble(2, MarkType.Watched)]);

        Assert.Equal([true, false, false], results.Select(r => r.IsSuccess));
        Assert.Equal(1, results[0].Result!.Value.GetProperty("episode_id").GetInt32());
        Assert.Equal("Episode not found", results[1].Message);
        Assert.Equal(999999999, results[1].Input!.Value.GetProperty("episode_id").GetInt32());
        Assert.Equal("Type is invalid.", results[2].Errors!.Value.GetProperty("type")[0].GetString());
    }

    [Fact]
    public async Task BulkScrobble_Unauthorized_Throws()
    {
        _handler.RespondWith(Unauthorized, 401);

        var ex = await Assert.ThrowsAsync<UnexpectedResponseStatusException>(
            () => _client.Scrobble.ScrobbleEpisodesAsync([new EpisodeScrobble(1, MarkType.Watched)]));

        Assert.Equal(HttpStatusCode.Unauthorized, ex.HttpResponseStatusCode);
    }

    [Theory]
    [InlineData("""{ "premium": 0 }""", PremiumLevel.None)]
    [InlineData("""{ "premium": 3 }""", PremiumLevel.Gold)]
    public async Task ValidateCredentials_ReturnsPremiumLevel(string body, PremiumLevel expected)
    {
        _handler.RespondWith(body);

        Assert.Equal(expected, await _client.ValidateCredentialsAsync());
    }

    [Fact]
    public async Task ValidateCredentials_Invalid_ReturnsNull()
    {
        _handler.RespondWith(Unauthorized, 401);

        Assert.Null(await _client.ValidateCredentialsAsync());
    }

    [Fact]
    public async Task AuthStart_ReturnsTokenAndConfirmUrl()
    {
        _handler.RespondWith("""{ "token": "abc", "confirm_url": "https://www.tvmaze.com/auth/confirm?token=abc" }""");

        var request = await _auth.StartAuthenticationAsync("jane@example.com");

        Assert.Equal("abc", request.Token);
        Assert.Equal("https://www.tvmaze.com/auth/confirm?token=abc", request.ConfirmUrl);
    }

    [Theory]
    [InlineData(404)]
    [InlineData(401)]
    public async Task AuthStart_UnknownOrUnconfirmedEmail_Throws(int status)
    {
        _handler.RespondWith("""{"name":"x","message":"Email address not found","code":0,"status":0}""", status);

        var ex = await Assert.ThrowsAsync<UnexpectedResponseStatusException>(() => _auth.StartAuthenticationAsync("nobody@example.com"));

        Assert.Equal((HttpStatusCode)status, ex.HttpResponseStatusCode);
    }

    [Fact]
    public async Task AuthPoll_MapsConfirmedPendingAndNotFound()
    {
        _handler
            .RespondWith("""{ "apikey": "the-key", "username": "jane" }""")
            .RespondWith("", 403)
            .RespondWith("", 404);

        var confirmed = await _auth.PollAuthenticationAsync("abc");
        var pending = await _auth.PollAuthenticationAsync("abc");
        var notFound = await _auth.PollAuthenticationAsync("abc");

        Assert.Equal((AuthenticationPollStatus.Confirmed, "the-key", "jane"), (confirmed.Status, confirmed.ApiKey, confirmed.Username));
        Assert.Equal(AuthenticationPollStatus.Pending, pending.Status);
        Assert.Equal(AuthenticationPollStatus.NotFound, notFound.Status);
    }

    [Fact]
    public async Task WaitForConfirmation_Confirmed_ReturnsKey()
    {
        _handler.RespondWith("""{ "apikey": "the-key", "username": "jane" }""");

        var result = await _auth.WaitForConfirmationAsync("abc", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal("the-key", result.ApiKey);
    }

    [Fact]
    public async Task WaitForConfirmation_NotFound_Throws()
    {
        _handler.RespondWith("", 404);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _auth.WaitForConfirmationAsync("abc", cancellationToken: TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task WaitForConfirmation_Pending_StopsWhenCancelled()
    {
        _handler.RespondWith("", 403);
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        cancellation.CancelAfter(TimeSpan.FromMilliseconds(200));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _auth.WaitForConfirmationAsync("abc", cancellationToken: cancellation.Token));

        Assert.Single(_handler.RecordedRequests);
    }
}
