using TvMaze.Api.Client.Models;
using Xunit;

namespace TvMaze.Api.Client.Integration.Tests;

public class ShowsEndpointIntegrationTests
{
    private readonly ITvMazeClient _tvMazeClient;

    public ShowsEndpointIntegrationTests()
    {
        _tvMazeClient = TestClient.Create();
    }

    [Fact]
    public async Task GetShowMainInformationAsync_ValidParameter_Success()
    {
        // arrange
        const int validShowId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowMainInformationAsync(validShowId);

        // assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetShowMainInformationAsync_ValidParameter_EmbedEpisodes_Success()
    {
        // arrange
        const int showId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowMainInformationAsync(showId, ShowEmbeddingFlags.Episodes);

        // assert
        Assert.NotNull(response?.Embedded?.Episodes);
        Assert.NotEmpty(response?.Embedded?.Episodes);
    }

    [Fact]
    public async Task GetShowMainInformationAsync_ValidParameter_EmbedPreviousEpisode_Success()
    {
        // arrange
        const int showId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowMainInformationAsync(showId, ShowEmbeddingFlags.PreviousEpisode);

        // assert
        Assert.NotNull(response?.Embedded?.PreviousEpisode);
    }

    [Fact]
    public async Task GetShowMainInformationAsync_ValidParameter_EmbedCast_Success()
    {
        // arrange
        const int showId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowMainInformationAsync(showId, ShowEmbeddingFlags.Cast);

        // assert
        Assert.NotNull(response?.Embedded?.Cast);
        Assert.NotEmpty(response?.Embedded?.Cast);
    }

    [Fact]
    public async Task GetShowMainInformationAsync_ValidParameter_EmbedMultiple_Success()
    {
        // arrange
        const int showId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowMainInformationAsync(showId, ShowEmbeddingFlags.Episodes | ShowEmbeddingFlags.Cast);

        // assert
        Assert.NotNull(response?.Embedded?.Episodes);
        Assert.NotEmpty(response?.Embedded?.Episodes);
        Assert.NotNull(response?.Embedded?.Cast);
        Assert.NotEmpty(response?.Embedded?.Cast);
    }

    [Fact]
    public async Task GetShowMainInformationAsync_ValidParameter_NotFound()
    {
        // arrange
        const int notFoundShowId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetShowMainInformationAsync(notFoundShowId);

        // assert
        Assert.Null(response);
    }

    [Fact]
    public async Task GetShowMainInformationAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidShowId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetShowMainInformationAsync(invalidShowId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetEpisodeListAsync_ValidParameter_Success()
    {
        // arrange
        const int validShowId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowEpisodeListAsync(validShowId);

        // assert
        Assert.NotNull(response);
        Assert.NotEmpty(response);
        Assert.DoesNotContain(response, episode => episode.Type != EpisodeType.Regular);
    }

    [Fact]
    public async Task GetEpisodeListAsync_ValidParameter_WithSpecials_Success()
    {
        // arrange
        const int validShowId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowEpisodeListAsync(validShowId, true);

        // assert
        Assert.NotNull(response);
        Assert.NotEmpty(response);
        Assert.Contains(response, episode => episode.Type != EpisodeType.Regular);
    }

    [Fact]
    public async Task GetEpisodeListAsync_ValidParameter_NotFound()
    {
        // arrange
        const int notFoundShowId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetShowEpisodeListAsync(notFoundShowId);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetEpisodeListAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidShowId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetShowEpisodeListAsync(invalidShowId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetShowSeasonsAsync_ValidParameter_Success()
    {
        // arrange
        const int validShowId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowSeasonsAsync(validShowId);

        // assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetShowSeasonsAsync_ValidParameter_NotFound()
    {
        // arrange
        const int notFoundShowId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetShowSeasonsAsync(notFoundShowId);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetShowSeasonsAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidShowId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetShowSeasonsAsync(invalidShowId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetSeasonEpisodesAsync_ValidParameter_Success()
    {
        // arrange
        const int validSeasonId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetSeasonEpisodesAsync(validSeasonId);

        // assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetSeasonEpisodesAsync_ValidParameter_NotFound()
    {
        // arrange
        const int notFoundSeasonId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetSeasonEpisodesAsync(notFoundSeasonId);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetSeasonEpisodesAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidSeasonId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetSeasonEpisodesAsync(invalidSeasonId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetEpisodeByNumberAsync_ValidParameter_Success()
    {
        // arrange
        const int validShowId = 1;
        const int validSeason = 1;
        const int validEpisodeNumber = 1;

        // act
        var response = await _tvMazeClient.Shows.GetEpisodeByNumberAsync(validShowId, validSeason, validEpisodeNumber);

        // assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetEpisodeByNumberAsync_ValidParameter_NotFound()
    {
        // arrange
        const int notFoundShowId = int.MaxValue;
        const int validSeason = 1;
        const int validEpisodeNumber = 1;

        // act
        var response = await _tvMazeClient.Shows.GetEpisodeByNumberAsync(notFoundShowId, validSeason, validEpisodeNumber);

        // assert
        Assert.Null(response);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 1, 0)]
    public async Task GetEpisodeByNumberAsync_InvalidParameters_ThrowsArgumentException(int showId, int season, int number)
    {
        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetEpisodeByNumberAsync(showId, season, number);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetEpisodesByDateAsync_ValidParameter_Success()
    {
        // arrange
        const int validShowId = 1;
        var validDate = new DateTime(2013, 06, 24);

        // act
        var response = await _tvMazeClient.Shows.GetEpisodesByDateAsync(validShowId, validDate);

        // assert
        Assert.NotNull(response);
        Assert.NotEmpty(response);
    }

    [Fact]
    public async Task GetEpisodesByDateAsync_ValidParameter_NoEpisodeFound()
    {
        // arrange
        const int validShowId = 1;
        var dateWithNoEpisodes = new DateTime(2013, 7, 2);

        // act
        var response = await _tvMazeClient.Shows.GetEpisodesByDateAsync(validShowId, dateWithNoEpisodes);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetEpisodesByDateAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidShowId = 0;
        var validDate = DateTime.Today;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetEpisodesByDateAsync(invalidShowId, validDate);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetShowCastAsync_ValidParameters_Success()
    {
        // arrange 
        const int validShowId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowCastAsync(validShowId);

        // assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetShowCastAsync_ValidParameters_NotFound()
    {
        // arrange
        const int notFoundShowId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetShowCastAsync(notFoundShowId);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetShowCastAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidShowId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetShowCastAsync(invalidShowId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetShowCrewAsync_ValidParameters_Success()
    {
        // arrange 
        const int validShowId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowCrewAsync(validShowId);

        // assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetShowCrewAsync_ValidParameters_NotFound()
    {
        // arrange 
        const int notFoundShowId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetShowCrewAsync(notFoundShowId);

        // assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetShowCrewAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidShowId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetShowCrewAsync(invalidShowId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetShowAkas_ValidParameters_Success()
    {
        // arrange 
        const int validShowId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowAkasAsync(validShowId);

        // assert
        Assert.NotNull(response);
        Assert.NotEmpty(response);
    }

    [Fact]
    public async Task GetShowAkas_ValidParameters_NotFound()
    {
        // arrange 
        const int notFoundShowId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetShowAkasAsync(notFoundShowId);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetShowAkas_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidShowId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetShowAkasAsync(invalidShowId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetShowImagesAsync_ValidParameters_Success()
    {
        // arrange 
        const int validShowId = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowImagesAsync(validShowId);

        // assert
        Assert.NotNull(response);
    }

    [Fact]
    public async Task GetShowImagesAsync_ValidParameters_NotFound()
    {
        // arrange 
        const int notFoundShowId = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetShowImagesAsync(notFoundShowId);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetShowImagesAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidShowId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetShowImagesAsync(invalidShowId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetShowsAsync_ValidParameters_Success()
    {
        // arrange 
        const int validPage = 1;

        // act
        var response = await _tvMazeClient.Shows.GetShowsAsync(validPage);

        // assert
        Assert.NotNull(response);
        Assert.NotEmpty(response);
    }

    [Fact]
    public async Task GetShowsAsync_ValidParameters_NotFound()
    {
        // arrange 
        const int notFoundPage = int.MaxValue;

        // act
        var response = await _tvMazeClient.Shows.GetShowsAsync(notFoundPage);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetShowsAsync_InvalidPage_ThrowsArgumentException()
    {
        // arrange
        const int invalidPage = -1;

        // act
        Func<Task> action = () => _tvMazeClient.Shows.GetShowImagesAsync(invalidPage);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetSeasonEpisodesAsync_WithGuestCastAndCrew_Success()
    {
        var episodes = (await _tvMazeClient.Shows.GetSeasonEpisodesAsync(1, EpisodeEmbeddingFlags.GuestCast | EpisodeEmbeddingFlags.GuestCrew)).ToList();

        Assert.NotEmpty(episodes);
        Assert.Contains(episodes, episode => episode.Embedded!.GuestCast.Any());
        Assert.Contains(episodes, episode => episode.Embedded!.GuestCrew.Any());
    }

    [Fact]
    public async Task GetShowAlternateListsAsync_ValidParameter_Success()
    {
        // Firefly has a DVD release order.
        var lists = (await _tvMazeClient.Shows.GetShowAlternateListsAsync(180)).ToList();

        Assert.Contains(lists, list => list.DvdRelease);
    }

    [Fact]
    public async Task GetAlternateListAsync_WithAlternateEpisodes_Success()
    {
        var list = await _tvMazeClient.Shows.GetAlternateListAsync(1, embedAlternateEpisodes: true);

        Assert.NotNull(list);
        Assert.Equal(1, list.Id);
        Assert.NotEmpty(list.Embedded!.AlternateEpisodes);
    }

    [Fact]
    public async Task GetAlternateEpisodesAsync_WithEpisodes_Success()
    {
        var episodes = (await _tvMazeClient.Shows.GetAlternateEpisodesAsync(1, embedEpisodes: true)).ToList();

        Assert.NotEmpty(episodes);
        Assert.All(episodes, episode => Assert.NotEmpty(episode.Embedded!.Episodes));
    }

    [Fact]
    public async Task AlternateLists_NotFound_ReturnNullOrEmpty()
    {
        Assert.Null(await _tvMazeClient.Shows.GetAlternateListAsync(int.MaxValue));
        Assert.Empty(await _tvMazeClient.Shows.GetAlternateEpisodesAsync(int.MaxValue));
    }
}
