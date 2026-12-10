using TvMaze.Api.Client.Models;
using Xunit;

namespace TvMaze.Api.Client.Integration.Tests;

public class UpdatesEndpointIntegrationTests
{
    private readonly ITvMazeClient _tvMazeClient;

    public UpdatesEndpointIntegrationTests()
    {
        _tvMazeClient = TestClient.Create();
    }

    [Fact]
    public async Task GetShowUpdatesAsync_Success()
    {
        var response = await _tvMazeClient.Updates.GetShowUpdatesAsync();

        Assert.NotNull(response);
    }

    [Theory]
    [InlineData(UpdatesSince.Day)]
    [InlineData(UpdatesSince.Week)]
    public async Task GetShowUpdatesAsync_Since_ReturnsRecentUpdates(UpdatesSince since)
    {
        var updates = (await _tvMazeClient.Updates.GetShowUpdatesAsync(since)).ToList();

        Assert.NotEmpty(updates);
        var oldest = DateTimeOffset.UtcNow.AddDays(since == UpdatesSince.Day ? -2 : -8).ToUnixTimeSeconds();
        Assert.All(updates, update => Assert.True(update.Timestamp > oldest));
    }

    [Fact]
    public async Task GetPersonUpdatesAsync_Success()
    {
        var updates = (await _tvMazeClient.Updates.GetPersonUpdatesAsync(UpdatesSince.Day)).ToList();

        Assert.NotEmpty(updates);
        Assert.All(updates, update => Assert.True(update.Id > 0));
    }
}
