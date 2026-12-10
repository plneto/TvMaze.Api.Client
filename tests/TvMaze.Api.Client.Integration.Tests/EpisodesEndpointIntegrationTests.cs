using TvMaze.Api.Client.Models;
using Xunit;

namespace TvMaze.Api.Client.Integration.Tests;

public class EpisodesEndpointIntegrationTests
{
    private const int ValidEpisodeIdRegularType = 1;
    private const int ValidEpisodeIdSignificantSpecialType = 13961;
    private const int ValidEpisodeIdInsignificantSpecialType = 13962;

    private readonly ITvMazeClient _tvMazeClient;

    public EpisodesEndpointIntegrationTests()
    {
        _tvMazeClient = TestClient.Create();
    }

    [Theory]
    [InlineData(ValidEpisodeIdRegularType, EpisodeType.Regular)]
    [InlineData(ValidEpisodeIdSignificantSpecialType, EpisodeType.SignificantSpecial)]
    [InlineData(ValidEpisodeIdInsignificantSpecialType, EpisodeType.InsignificantSpecial)]
    public async Task GetEpisodeByIdAsync_ValidParameter_Success(int episodeId, EpisodeType expectedType)
    {
        // act
        var response = await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(episodeId);

        // assert
        Assert.NotNull(response);
        Assert.Equal(expectedType, response.Type);
    }

    [Fact]
    public async Task GetEpisodeByIdAsync_ValidParameter_EmbeddedShow_Success()
    {
        // arrange
        const int episodeId = 1;

        // act
        var response = await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(episodeId, EpisodeEmbeddingFlags.Show);

        // assert
        Assert.NotNull(response?.Embedded?.Show);
        Assert.Equal(1, response!.Embedded!.Show!.Id);
    }

    [Fact]
    public async Task GetEpisodeByIdAsync_ValidParameter_NotFound()
    {
        // arrange
        const int episodeId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(episodeId);

        // assert
        Assert.Null(response);
    }

    [Fact]
    public async Task GetEpisodeGuestCastAsync_ValidParameter_Success()
    {
        var guestCast = (await _tvMazeClient.Episodes.GetEpisodeGuestCastAsync(1)).ToList();

        Assert.NotEmpty(guestCast);
        Assert.All(guestCast, cast => Assert.NotNull(cast.Person));
        Assert.All(guestCast, cast => Assert.NotNull(cast.Character));
    }

    [Fact]
    public async Task GetEpisodeGuestCrewAsync_ValidParameter_Success()
    {
        var guestCrew = (await _tvMazeClient.Episodes.GetEpisodeGuestCrewAsync(1)).ToList();

        Assert.NotEmpty(guestCrew);
        Assert.All(guestCrew, crew => Assert.False(string.IsNullOrEmpty(crew.GuestCrewType)));
    }

    [Fact]
    public async Task GetEpisodeGuestCastAndCrewAsync_NotFound_ReturnsEmpty()
    {
        Assert.Empty(await _tvMazeClient.Episodes.GetEpisodeGuestCastAsync(int.MaxValue));
        Assert.Empty(await _tvMazeClient.Episodes.GetEpisodeGuestCrewAsync(int.MaxValue));
    }
}
