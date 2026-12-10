using System.Text;
using TvMaze.Api.Client.Models.User;
using TvMaze.Api.Client.Tests.Fakes;
using Xunit;

namespace TvMaze.Api.Client.Tests.UserApi;

/// <summary>
/// Contract tests for the requests the user API client sends: method, URL, credentials and exact JSON body,
/// per the TVmaze user API spec (https://static.tvmaze.com/apidoc/v1.yaml).
/// </summary>
public class UserApiRequestTests
{
    private static readonly string ExpectedAuthorization =
        "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("jane:s3cr3t-key"));

    private readonly FakeHttpMessageHandler _handler = new();
    private readonly ITvMazeUserClient _client;

    public UserApiRequestTests()
    {
        _client = new TvMazeUserClient("jane", "s3cr3t-key", new HttpClient(_handler));
    }

    [Fact]
    public async Task EveryEndpoint_SendsTheDocumentedRequest()
    {
        var watchedAt = DateTimeOffset.FromUnixTimeSeconds(1700000000);

        await _client.MarkedEpisodes.GetMarkedEpisodesAsync();
        await _client.MarkedEpisodes.GetMarkedEpisodesAsync(showId: 82);
        await _client.MarkedEpisodes.GetMarkedEpisodeAsync(4952);
        await _client.MarkedEpisodes.MarkEpisodeAsync(4952, MarkType.Watched, watchedAt);
        await _client.MarkedEpisodes.MarkEpisodeAsync(4952, MarkType.Skipped);
        await _client.MarkedEpisodes.UnmarkEpisodeAsync(4952);

        await _client.Follows.GetFollowedShowsAsync();
        await _client.Follows.GetFollowedShowsAsync(embedShow: true);
        await _client.Follows.GetFollowedShowAsync(82);
        await _client.Follows.FollowShowAsync(82);
        await _client.Follows.UnfollowShowAsync(82);
        await _client.Follows.GetFollowedPeopleAsync(embedPerson: true);
        await _client.Follows.GetFollowedPersonAsync(1);
        await _client.Follows.FollowPersonAsync(1);
        await _client.Follows.UnfollowPersonAsync(1);
        await _client.Follows.GetFollowedNetworksAsync(embedNetwork: true);
        await _client.Follows.GetFollowedNetworkAsync(8);
        await _client.Follows.FollowNetworkAsync(8);
        await _client.Follows.UnfollowNetworkAsync(8);
        await _client.Follows.GetFollowedWebChannelsAsync(embedWebChannel: true);
        await _client.Follows.GetFollowedWebChannelAsync(1);
        await _client.Follows.FollowWebChannelAsync(1);
        await _client.Follows.UnfollowWebChannelAsync(1);

        await _client.Tags.GetTagsAsync();
        await _client.Tags.UpdateTagAsync(5, "Weekend binge");
        await _client.Tags.DeleteTagAsync(5);
        await _client.Tags.GetTaggedShowsAsync(5, embedShow: true);
        await _client.Tags.TagShowAsync(5, 82);
        await _client.Tags.UntagShowAsync(5, 82);

        await _client.Votes.GetShowVotesAsync(embedShow: true);
        await _client.Votes.GetShowVoteAsync(82);
        await _client.Votes.VoteForShowAsync(82, 9);
        await _client.Votes.RemoveShowVoteAsync(82);
        await _client.Votes.GetEpisodeVotesAsync();
        await _client.Votes.GetEpisodeVoteAsync(4952);
        await _client.Votes.VoteForEpisodeAsync(4952, 10);
        await _client.Votes.RemoveEpisodeVoteAsync(4952);

        await _client.Scrobble.GetShowScrobblesAsync(82);
        await _client.Scrobble.GetShowScrobblesAsync(82, MarkType.Acquired, embedEpisode: true);
        await _client.Scrobble.ScrobbleEpisodeAsync(4952, MarkType.Acquired, watchedAt);

        await _client.ValidateCredentialsAsync();

        Assert.Equal(
            [
                "GET https://api.tvmaze.com/v1/user/episodes",
                "GET https://api.tvmaze.com/v1/user/episodes?show_id=82",
                "GET https://api.tvmaze.com/v1/user/episodes/4952",
                """PUT https://api.tvmaze.com/v1/user/episodes/4952 {"marked_at":1700000000,"type":0}""",
                """PUT https://api.tvmaze.com/v1/user/episodes/4952 {"type":2}""",
                "DELETE https://api.tvmaze.com/v1/user/episodes/4952",

                "GET https://api.tvmaze.com/v1/user/follows/shows",
                "GET https://api.tvmaze.com/v1/user/follows/shows?embed=show",
                "GET https://api.tvmaze.com/v1/user/follows/shows/82",
                "PUT https://api.tvmaze.com/v1/user/follows/shows/82",
                "DELETE https://api.tvmaze.com/v1/user/follows/shows/82",
                "GET https://api.tvmaze.com/v1/user/follows/people?embed=person",
                "GET https://api.tvmaze.com/v1/user/follows/people/1",
                "PUT https://api.tvmaze.com/v1/user/follows/people/1",
                "DELETE https://api.tvmaze.com/v1/user/follows/people/1",
                "GET https://api.tvmaze.com/v1/user/follows/networks?embed=network",
                "GET https://api.tvmaze.com/v1/user/follows/networks/8",
                "PUT https://api.tvmaze.com/v1/user/follows/networks/8",
                "DELETE https://api.tvmaze.com/v1/user/follows/networks/8",
                "GET https://api.tvmaze.com/v1/user/follows/webchannels?embed=webchannel",
                "GET https://api.tvmaze.com/v1/user/follows/webchannels/1",
                "PUT https://api.tvmaze.com/v1/user/follows/webchannels/1",
                "DELETE https://api.tvmaze.com/v1/user/follows/webchannels/1",

                "GET https://api.tvmaze.com/v1/user/tags",
                """PATCH https://api.tvmaze.com/v1/user/tags/5 {"name":"Weekend binge"}""",
                "DELETE https://api.tvmaze.com/v1/user/tags/5",
                "GET https://api.tvmaze.com/v1/user/tags/5/shows?embed=show",
                "PUT https://api.tvmaze.com/v1/user/tags/5/shows/82",
                "DELETE https://api.tvmaze.com/v1/user/tags/5/shows/82",

                "GET https://api.tvmaze.com/v1/user/votes/shows?embed=show",
                "GET https://api.tvmaze.com/v1/user/votes/shows/82",
                """PUT https://api.tvmaze.com/v1/user/votes/shows/82 {"vote":9}""",
                "DELETE https://api.tvmaze.com/v1/user/votes/shows/82",
                "GET https://api.tvmaze.com/v1/user/votes/episodes",
                "GET https://api.tvmaze.com/v1/user/votes/episodes/4952",
                """PUT https://api.tvmaze.com/v1/user/votes/episodes/4952 {"vote":10}""",
                "DELETE https://api.tvmaze.com/v1/user/votes/episodes/4952",

                "GET https://api.tvmaze.com/v1/scrobble/shows/82",
                "GET https://api.tvmaze.com/v1/scrobble/shows/82?type=1&embed=episode",
                """PUT https://api.tvmaze.com/v1/scrobble/episodes/4952 {"marked_at":1700000000,"type":1}""",

                "GET https://api.tvmaze.com/v1/auth/validate",
            ],
            _handler.RecordedRequests.Select(Describe));

        Assert.All(_handler.RecordedRequests, r => Assert.Equal(ExpectedAuthorization, r.Authorization));
        Assert.All(_handler.RecordedRequests.Where(r => r.Body != null), r => Assert.Equal("application/json", r.ContentType));
    }

    [Fact]
    public async Task CreateTag_PostsName()
    {
        _handler.RespondWith("""{ "id": 5, "name": "Weekend" }""");

        var tag = await _client.Tags.CreateTagAsync("Weekend");

        Assert.Equal(5, tag.Id);
        Assert.Equal("""POST https://api.tvmaze.com/v1/user/tags {"name":"Weekend"}""", Describe(Assert.Single(_handler.RecordedRequests)));
    }

    [Fact]
    public async Task BulkScrobbles_PostTheDocumentedBodies()
    {
        _handler.RespondWith("""[ { "code": 200 } ]""");
        var watchedAt = DateTimeOffset.FromUnixTimeSeconds(1700000000);

        await _client.Scrobble.ScrobbleEpisodesAsync(
            [new EpisodeScrobble(1, MarkType.Watched, watchedAt), new EpisodeScrobble(2, MarkType.Acquired)]);
        await _client.Scrobble.ScrobbleShowEpisodesAsync(
            ShowReference.TvMaze(82),
            [
                ShowEpisodeScrobble.ByNumber(1, 2, MarkType.Watched, watchedAt),
                ShowEpisodeScrobble.ByAirDate(new DateTime(2011, 4, 17, 21, 0, 0), MarkType.Skipped),
            ]);
        await _client.Scrobble.ScrobbleShowEpisodesAsync(ShowReference.TheTvdb(121361), [ShowEpisodeScrobble.ByNumber(1, 1, MarkType.Watched)]);
        await _client.Scrobble.ScrobbleShowEpisodesAsync(ShowReference.Imdb("tt0944947"), [ShowEpisodeScrobble.ByNumber(1, 1, MarkType.Watched)]);

        Assert.Equal(
            [
                """POST https://api.tvmaze.com/v1/scrobble/episodes [{"episode_id":1,"marked_at":1700000000,"type":0},{"episode_id":2,"type":1}]""",
                """POST https://api.tvmaze.com/v1/scrobble/shows?tvmaze_id=82 [{"season":1,"episode":2,"marked_at":1700000000,"type":0},{"airdate":"2011-04-17","type":2}]""",
                """POST https://api.tvmaze.com/v1/scrobble/shows?thetvdb_id=121361 [{"season":1,"episode":1,"type":0}]""",
                """POST https://api.tvmaze.com/v1/scrobble/shows?imdb_id=tt0944947 [{"season":1,"episode":1,"type":0}]""",
            ],
            _handler.RecordedRequests.Select(Describe));
    }

    [Fact]
    public async Task Auth_StartAndPoll_SendNoCredentials()
    {
        _handler
            .RespondWith("""{ "token": "abc", "confirm_url": "https://www.tvmaze.com/auth/confirm?token=abc" }""")
            .RespondWith("""{ "apikey": "key", "username": "jane" }""");
        var auth = new TvMazeAuthClient(new HttpClient(_handler));

        await auth.StartAuthenticationAsync("jane@example.com", emailConfirmation: false);
        await auth.PollAuthenticationAsync("abc");

        Assert.Equal(
            [
                """POST https://api.tvmaze.com/v1/auth/start {"email":"jane@example.com","email_confirmation":false}""",
                """POST https://api.tvmaze.com/v1/auth/poll {"token":"abc"}""",
            ],
            _handler.RecordedRequests.Select(Describe));
        Assert.All(_handler.RecordedRequests, r => Assert.Null(r.Authorization));
    }

    [Fact]
    public async Task Credentials_AreNotAddedToTheSharedHttpClient()
    {
        var shared = new HttpClient(_handler);
        var userClient = new TvMazeUserClient("jane", "s3cr3t-key", shared);
        var publicClient = new TvMazeClient(shared);

        await userClient.Tags.GetTagsAsync();
        await publicClient.Shows.GetShowMainInformationAsync(1);

        Assert.Null(shared.DefaultRequestHeaders.Authorization);
        Assert.Equal(ExpectedAuthorization, _handler.RecordedRequests[0].Authorization);
        Assert.Null(_handler.RecordedRequests[1].Authorization);
    }

    [Fact]
    public async Task InvalidArguments_ThrowWithoutSendingRequests()
    {
        Assert.Throws<ArgumentNullException>(() => new TvMazeUserClient("", "key"));
        Assert.Throws<ArgumentNullException>(() => new TvMazeUserClient("jane", ""));

        await Assert.ThrowsAsync<ArgumentException>(() => _client.MarkedEpisodes.MarkEpisodeAsync(0, MarkType.Watched));
        await Assert.ThrowsAsync<ArgumentException>(() => _client.Follows.FollowShowAsync(-1));
        await Assert.ThrowsAsync<ArgumentException>(() => _client.Tags.TagShowAsync(1, 0));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _client.Tags.CreateTagAsync(" "));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _client.Votes.VoteForShowAsync(1, 0));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _client.Votes.VoteForEpisodeAsync(1, 11));
        await Assert.ThrowsAsync<ArgumentException>(() => _client.Scrobble.ScrobbleEpisodesAsync([]));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _client.Scrobble.ScrobbleShowEpisodesAsync(null!, [ShowEpisodeScrobble.ByNumber(1, 1, MarkType.Watched)]));
        Assert.Throws<ArgumentNullException>(() => ShowReference.Imdb(""));

        Assert.Empty(_handler.RecordedRequests);
    }

    private static string Describe(RecordedRequest request) =>
        $"{request.Method} {Uri.UnescapeDataString(request.Uri.AbsoluteUri)}" + (request.Body == null ? "" : " " + request.Body);
}
