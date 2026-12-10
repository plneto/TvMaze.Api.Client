using System.Net;
using TvMaze.Api.Client.Configuration;
using TvMaze.Api.Client.Constants;
using TvMaze.Api.Client.Exceptions;
using TvMaze.Api.Client.Models;
using TvMaze.Api.Client.Tests.Fakes;
using Xunit;

namespace TvMaze.Api.Client.Tests.Contract;

/// <summary>
/// Contract tests for the exact URLs sent to TVmaze and for how status codes are handled
/// (404, unexpected statuses, 429 retries).
/// </summary>
public class RequestAndStatusHandlingTests
{
    private readonly FakeHttpMessageHandler _handler = new();
    private readonly ITvMazeClient _tvMazeClient;

    public RequestAndStatusHandlingTests()
    {
        _tvMazeClient = new TvMazeClient(new HttpClient(_handler));
    }

    [Fact]
    public async Task Requests_UseTvMazeBaseUrl()
    {
        await _tvMazeClient.Shows.GetShowMainInformationAsync(1);

        Assert.Equal("https://api.tvmaze.com/shows/1", Assert.Single(_handler.Requests).AbsoluteUri);
    }

    [Theory]
    [InlineData("https://proxy.example.com/tvmaze/")]
    [InlineData("https://proxy.example.com/tvmaze")]
    public async Task Requests_UseCallerProvidedBaseAddress(string baseAddress)
    {
        var client = new TvMazeClient(new HttpClient(_handler) { BaseAddress = new Uri(baseAddress) });

        await client.Shows.GetShowMainInformationAsync(1);

        Assert.Equal("https://proxy.example.com/tvmaze/shows/1", Assert.Single(_handler.Requests).AbsoluteUri);
    }

    [Fact]
    public async Task Embeddings_AreSentAsRepeatedEmbedArrayParameters()
    {
        await _tvMazeClient.Shows.GetShowMainInformationAsync(1, ShowEmbeddingFlags.Episodes | ShowEmbeddingFlags.Cast);
        await _tvMazeClient.Search.ShowSingleSearchAsync("girls", ShowEmbeddingFlags.NextEpisode);
        await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(1, EpisodeEmbeddingFlags.Show);

        Assert.Equal(
            [
                "https://api.tvmaze.com/shows/1?embed[]=episodes&embed[]=cast",
                "https://api.tvmaze.com/singlesearch/shows?q=girls&embed[]=nextepisode",
                "https://api.tvmaze.com/episodes/1?embed[]=show",
            ],
            _handler.Requests.Select(u => Uri.UnescapeDataString(u.AbsoluteUri)));
    }

    [Fact]
    public async Task QueryParameters_AreFormattedAsTvMazeExpects()
    {
        await _tvMazeClient.Shows.GetShowEpisodeListAsync(1, includeSpecials: true);
        await _tvMazeClient.Shows.GetShowsAsync(2);
        await _tvMazeClient.Shows.GetEpisodesByDateAsync(1, new DateTime(2013, 7, 1));
        await _tvMazeClient.Shows.GetEpisodeByNumberAsync(1, 2, 3);
        await _tvMazeClient.Lookup.GetShowByTvRageIdAsync(24493);
        await _tvMazeClient.Lookup.GetShowByTheTvdbIdAsync(81189);
        await _tvMazeClient.Lookup.GetShowByImdbIdAsync("tt0944947");

        Assert.Equal(
            [
                "https://api.tvmaze.com/shows/1/episodes?specials=1",
                "https://api.tvmaze.com/shows?page=2",
                "https://api.tvmaze.com/shows/1/episodesbydate?date=2013-07-01",
                "https://api.tvmaze.com/shows/1/episodebynumber?season=2&number=3",
                "https://api.tvmaze.com/lookup/shows?tvrage=24493",
                "https://api.tvmaze.com/lookup/shows?thetvdb=81189",
                "https://api.tvmaze.com/lookup/shows?imdb=tt0944947",
            ],
            _handler.Requests.Select(u => u.AbsoluteUri));
    }

    [Theory]
    [InlineData("la casa de papél", "q=la%20casa%20de%20pap%C3%A9l")]
    [InlineData("law & order", "q=law%20%26%20order")]
    [InlineData("50/50?#", "q=50%2F50%3F%23")]
    public async Task SearchQuery_IsEscaped(string query, string expectedQueryString)
    {
        await _tvMazeClient.Search.ShowSearchAsync(query);

        Assert.Equal("?" + expectedQueryString, Assert.Single(_handler.Requests).Query);
    }

    [Fact]
    public async Task NotFound_ReturnsNullForSingleItems_AndEmptyForLists()
    {
        _handler.RespondWith("""{"name":"Not Found","message":"","code":0,"status":404}""", (int)HttpStatusCode.NotFound);

        Assert.Null(await _tvMazeClient.Shows.GetShowMainInformationAsync(1));
        Assert.Empty(await _tvMazeClient.Shows.GetShowCastAsync(1));
        Assert.Empty(await _tvMazeClient.Updates.GetShowUpdatesAsync());
    }

    [Fact]
    public async Task UnexpectedStatus_ThrowsWithStatusCode()
    {
        _handler.RespondWith("boom", (int)HttpStatusCode.InternalServerError);

        var ex = await Assert.ThrowsAsync<UnexpectedResponseStatusException>(
            () => _tvMazeClient.Shows.GetShowMainInformationAsync(1));

        Assert.Equal(HttpStatusCode.InternalServerError, ex.HttpResponseStatusCode);
    }

    [Fact]
    public async Task RetryStrategy_RateLimitedThenOk_ReturnsResponseBody()
    {
        _handler
            .RespondWith(string.Empty, HttpStatusCodes.TooManyAttempts)
            .RespondWith(string.Empty, HttpStatusCodes.TooManyAttempts)
            .RespondWith("""{ "id": 42, "name": "Retried" }""");
        var client = new TvMazeClient(new HttpClient(_handler), new RetryRateLimitingStrategy(5, TimeSpan.FromMilliseconds(1)));

        var show = await client.Shows.GetShowMainInformationAsync(42);

        Assert.Equal(3, _handler.Requests.Count);
        Assert.Equal("Retried", show?.Name);
    }

    [Fact]
    public void RetryStrategy_NegativeRetries_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RetryRateLimitingStrategy(-1, TimeSpan.Zero));
    }
}
