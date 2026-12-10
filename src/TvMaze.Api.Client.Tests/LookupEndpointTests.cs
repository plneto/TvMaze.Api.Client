using System.Net;
using AutoFixture;
using TvMaze.Api.Client.Tests.Fakes;
using TvMaze.Api.Client.Models;
using Xunit;

namespace TvMaze.Api.Client.Tests;

public class LookupEndpointTests
{
    private readonly Fixture _fixture;
    private readonly FakeHttpMessageHandler _handler;
    private readonly ITvMazeClient _tvMazeClient;

    public LookupEndpointTests()
    {
        _fixture = new Fixture();
        _handler = new FakeHttpMessageHandler();
        _tvMazeClient = new TvMazeClient(new HttpClient(_handler));
    }

    [Fact]
    public async Task GetShowByTvRageIdAsync_ValidId_CallsCorrectUrl()
    {
        // arrange
        var tvRageId = _fixture.Create<int>();

        // act
        await _tvMazeClient.Lookup.GetShowByTvRageIdAsync(tvRageId);

        // assert
        Assert.EndsWith($"/lookup/shows?tvrage={tvRageId}", Assert.Single(_handler.Requests).AbsoluteUri);
    }

    [Fact]
    public async Task GetShowByTvRageIdAsync_ValidId_ReturnsExpectedShow()
    {
        // arrange
        var tvRageId = _fixture.Create<int>();
        var expectedShow = _fixture.Build<Show>().Without(x => x.Embedded).Create();

        _handler.RespondWithJson(expectedShow, (int)HttpStatusCode.OK);

        // act
        var response = await _tvMazeClient.Lookup.GetShowByTvRageIdAsync(tvRageId);

        // assert
        Assert.Equivalent(expectedShow, response);
    }

    [Fact]
    public async Task GetShowByTvRageIdAsync_ValidIdNotFound_ReturnsNull()
    {
        // arrange
        var tvRageId = _fixture.Create<int>();

        _handler.RespondWithJson("Not Found", (int)HttpStatusCode.NotFound);

        // act
        var response = await _tvMazeClient.Lookup.GetShowByTvRageIdAsync(tvRageId);

        // assert
        Assert.Null(response);
    }

    [Fact]
    public async Task GetShowByTvRageIdAsync_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidTvRageId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Lookup.GetShowByTvRageIdAsync(invalidTvRageId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetLookupByTheTvdbId_InvalidId_ThrowsArgumentException()
    {
        // arrange
        const int invalidTheTvdbId = 0;

        // act
        Func<Task> action = () => _tvMazeClient.Lookup.GetShowByTheTvdbIdAsync(invalidTheTvdbId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task GetLookupByImdbId_InvalidId_ThrowsArgumentNullException()
    {
        // arrange
        const string invalidImdbId = null;

        // act
        Func<Task> action = () => _tvMazeClient.Lookup.GetShowByImdbIdAsync(invalidImdbId);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentNullException>(action);
    }
}