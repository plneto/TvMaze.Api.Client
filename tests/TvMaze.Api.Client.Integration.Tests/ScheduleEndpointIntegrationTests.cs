using Xunit;

namespace TvMaze.Api.Client.Integration.Tests;

public class ScheduleEndpointIntegrationTests
{
    private readonly ITvMazeClient _tvMazeClient = TestClient.Create();

    [Fact]
    public async Task GetScheduleAsync_CountryAndDate_ReturnsEpisodesWithShows()
    {
        var episodes = (await _tvMazeClient.Schedule.GetScheduleAsync("GB", new DateTime(2024, 12, 2))).ToList();

        Assert.NotEmpty(episodes);
        Assert.All(episodes, episode => Assert.NotNull(episode.Show));
        // Episodes airing after midnight can be listed under the previous broadcast day.
        Assert.Contains(episodes, episode => episode.AirDate == "2024-12-02");
    }

    [Fact]
    public async Task GetScheduleAsync_Defaults_Success()
    {
        var episodes = await _tvMazeClient.Schedule.GetScheduleAsync();

        Assert.NotNull(episodes);
    }

    [Fact]
    public async Task GetWebScheduleAsync_GlobalOnly_ReturnsEpisodesWithEmbeddedShows()
    {
        var episodes = (await _tvMazeClient.Schedule.GetWebScheduleAsync(new DateTime(2024, 12, 2), countryCode: "")).ToList();

        Assert.NotEmpty(episodes);
        Assert.All(episodes, episode => Assert.NotNull(episode.Embedded?.Show));
    }

    [Fact]
    public async Task GetWebScheduleAsync_Country_Success()
    {
        var episodes = await _tvMazeClient.Schedule.GetWebScheduleAsync(new DateTime(2024, 12, 2), "US");

        Assert.NotEmpty(episodes);
    }
}
