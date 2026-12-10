using System.Net;
using Flurl.Http.Testing;
using TvMaze.Api.Client.Configuration;
using TvMaze.Api.Client.Constants;
using TvMaze.Api.Client.Exceptions;
using TvMaze.Api.Client.Models;
using Xunit;

namespace TvMaze.Api.Client.Tests.Contract;

/// <summary>
/// Contract tests for how requests are built (Flurl URL/query handling) and how status codes
/// are handled (Flurl responses, Polly retries), so dependency upgrades that change either fail CI.
/// </summary>
public class RequestAndStatusHandlingTests : IDisposable
{
    private readonly HttpTest _httpTest = new();
    private readonly ITvMazeClient _tvMazeClient = new TvMazeClient();

    [Fact]
    public async Task Requests_UseTvMazeBaseUrl()
    {
        await _tvMazeClient.Shows.GetShowMainInformationAsync(1);

        Assert.Equal("https://api.tvmaze.com/shows/1", Assert.Single(_httpTest.CallLog).Request.Url.ToString());
    }

    [Fact]
    public async Task Requests_UseCallerProvidedBaseAddress()
    {
        var client = new TvMazeClient(new HttpClient { BaseAddress = new Uri("https://proxy.example.com/tvmaze/") });

        await client.Shows.GetShowMainInformationAsync(1);

        Assert.Equal("https://proxy.example.com/tvmaze/shows/1", Assert.Single(_httpTest.CallLog).Request.Url.ToString());
    }

    [Fact]
    public async Task ShowEmbeddings_AreSentAsRepeatedEmbedArrayParameters()
    {
        await _tvMazeClient.Shows.GetShowMainInformationAsync(1, ShowEmbeddingFlags.Episodes | ShowEmbeddingFlags.Cast);

        var url = Assert.Single(_httpTest.CallLog).Request.Url;
        Assert.Equal("/shows/1", url.Path);
        Assert.Equal(["episodes", "cast"], url.QueryParams.GetAll("embed[]").Select(v => v.ToString()));
    }

    [Fact]
    public async Task EpisodeEmbeddings_AreSentAsEmbedArrayParameter()
    {
        await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(1, EpisodeEmbeddingFlags.Show);

        var url = Assert.Single(_httpTest.CallLog).Request.Url;
        Assert.Equal(["show"], url.QueryParams.GetAll("embed[]").Select(v => v.ToString()));
    }

    [Fact]
    public async Task QueryParameters_AreFormattedAsTvMazeExpects()
    {
        await _tvMazeClient.Shows.GetShowEpisodeListAsync(1, includeSpecials: true);
        await _tvMazeClient.Shows.GetShowsAsync(2);
        await _tvMazeClient.Shows.GetEpisodesByDateAsync(1, new DateTime(2013, 7, 1));
        await _tvMazeClient.Shows.GetEpisodeByNumberAsync(1, 2, 3);

        var urls = _httpTest.CallLog.Select(c => c.Request.Url.ToString()).ToList();
        Assert.Equal(
            [
                "https://api.tvmaze.com/shows/1/episodes?specials=1",
                "https://api.tvmaze.com/shows?page=2",
                "https://api.tvmaze.com/shows/1/episodesbydate?date=2013-07-01",
                "https://api.tvmaze.com/shows/1/episodebynumber?season=2&number=3",
            ],
            urls);
    }

    [Fact]
    public async Task SearchQuery_WithSpacesAndNonAscii_IsSentEncoded()
    {
        await _tvMazeClient.Search.ShowSearchAsync("la casa de papél");

        var url = Assert.Single(_httpTest.CallLog).Request.Url;
        Assert.Equal("la casa de papél", url.QueryParams.FirstOrDefault("q")?.ToString());
        Assert.DoesNotContain(" ", url.ToString());
    }

    [Fact]
    public async Task NotFound_ReturnsNullForSingleItems_AndEmptyForLists()
    {
        _httpTest.RespondWith("""{"name":"Not Found","message":"","code":0,"status":404}""", (int)HttpStatusCode.NotFound);

        Assert.Null(await _tvMazeClient.Shows.GetShowMainInformationAsync(1));
        Assert.Empty(await _tvMazeClient.Shows.GetShowCastAsync(1));
        Assert.Empty(await _tvMazeClient.Updates.GetShowUpdatesAsync());
    }

    [Fact]
    public async Task UnexpectedStatus_ThrowsWithStatusCode()
    {
        _httpTest.RespondWith("boom", (int)HttpStatusCode.InternalServerError);

        var ex = await Assert.ThrowsAsync<UnexpectedResponseStatusException>(
            () => _tvMazeClient.Shows.GetShowMainInformationAsync(1));

        Assert.Equal(HttpStatusCode.InternalServerError, ex.HttpResponseStatusCode);
    }

    [Fact]
    public async Task RetryStrategy_RateLimitedThenOk_ReturnsResponseBody()
    {
        _httpTest
            .RespondWith(string.Empty, HttpStatusCodes.TooManyAttempts)
            .RespondWith(string.Empty, HttpStatusCodes.TooManyAttempts)
            .RespondWith("""{ "id": 42, "name": "Retried" }""");
        var client = new TvMazeClient(new HttpClient(), new RetryRateLimitingStrategy(5, TimeSpan.FromMilliseconds(1)));

        var show = await client.Shows.GetShowMainInformationAsync(42);

        Assert.Equal(3, _httpTest.CallLog.Count);
        Assert.Equal("Retried", show?.Name);
    }

    public void Dispose() => _httpTest.Dispose();
}
