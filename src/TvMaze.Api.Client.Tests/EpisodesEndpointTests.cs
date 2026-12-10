using System.Net;
using AutoFixture;
using TvMaze.Api.Client.Tests.Fakes;
using TvMaze.Api.Client.Models;
using Xunit;

namespace TvMaze.Api.Client.Tests;

public class EpisodesEndpointTests
{
    private readonly Fixture _fixture;
    private readonly FakeHttpMessageHandler _handler;
    private readonly ITvMazeClient _tvMazeClient;

    public EpisodesEndpointTests()
    {
        _fixture = new Fixture();
        _handler = new FakeHttpMessageHandler();
        _tvMazeClient = new TvMazeClient(new HttpClient(_handler));
    }

    [Fact]
    public async Task GetEpisodeByIdAsync_ValidId_CallsCorrectUrl()
    {
        // arrange
        var episodeId = _fixture.Create<int>();

        // act
        await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(episodeId);

        // assert
        Assert.EndsWith($"/episodes/{episodeId}", Assert.Single(_handler.Requests).AbsoluteUri);
    }

    [Fact]
    public async Task GetEpisodeByIdAsync_ValidId_ReturnsExpectedEpisode()
    {
        // arrange
        var episodeId = _fixture.Create<int>();
        var expectedEpisode = _fixture.Build<Episode>().Without(x => x.Embedded).Create();

        _handler.RespondWithJson(expectedEpisode, (int)HttpStatusCode.OK);

        // act
        var response = await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(episodeId);

        // assert
        Assert.Equivalent(expectedEpisode, response);
    }

    [Fact]
    public async Task GetEpisodeByIdAsync_ValidIdNotFound_ReturnsNull()
    {
        // arrange
        var episodeId = _fixture.Create<int>();

        _handler.RespondWithJson("Not Found", (int)HttpStatusCode.NotFound);

        // act
        var response = await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(episodeId);

        // assert
        Assert.Null(response);
    }

    [Fact]
    public async Task GetEpisodeByIdAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidEpisodeId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(invalidEpisodeId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }
}