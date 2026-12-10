using TvMaze.Api.Client.Models;
using Xunit;

namespace TvMaze.Api.Client.Integration.Tests;

public class SearchEndpointIntegrationTests
{
    private readonly ITvMazeClient _tvMazeClient;

    public SearchEndpointIntegrationTests()
    {
        _tvMazeClient = TestClient.Create();
    }

    [Fact]
    public async Task ShowSearchAsync_ValidParameter_Success()
    {
        // arrange
        const string query = "cars";

        // act
        var response = await _tvMazeClient.Search.ShowSearchAsync(query);

        // assert
        Assert.NotNull(response);
        Assert.NotEmpty(response);
    }

    [Fact]
    public async Task ShowSearchAsync_ValidParameter_NoResult()
    {
        // arrange
        const string query = "cars123456";

        // act
        var response = await _tvMazeClient.Search.ShowSearchAsync(query);

        // assert
        Assert.NotNull(response);
        Assert.Empty(response);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task ShowSearchAsync_InvalidQuery_ThrowsArgumentNullException(string query)
    {
        // act
        Func<Task> action = () => _tvMazeClient.Search.ShowSearchAsync(query);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentNullException>(action);
    }

    [Fact]
    public async Task ShowSingleSearchAsync_ValidParameter_Success()
    {
        // arrange
        const string query = "girls";

        // act
        var response = await _tvMazeClient.Search.ShowSingleSearchAsync(query);

        // assert
        Assert.NotNull(response);
        Assert.Equal(139, response!.Id);
    }

    [Fact]
    public async Task ShowSingleSearchAsync_ValidParameter_Embed_Success()
    {
        // arrange
        const string query = "girls";

        // act
        var response = await _tvMazeClient.Search.ShowSingleSearchAsync(query, ShowEmbeddingFlags.Episodes | ShowEmbeddingFlags.Cast);

        // assert
        Assert.NotNull(response?.Embedded?.Cast);
        Assert.NotEmpty(response?.Embedded?.Cast);
        Assert.NotNull(response?.Embedded?.Episodes);
        Assert.NotEmpty(response?.Embedded?.Episodes);
    }

    [Fact]
    public async Task ShowSingleSearchAsync_ValidParameter_NoResult()
    {
        // arrange
        const string query = "girls123456";

        // act
        var response = await _tvMazeClient.Search.ShowSingleSearchAsync(query);

        // assert
        Assert.Null(response);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task ShowSingleSearchAsync_InvalidQuery_ThrowsArgumentNullException(string query)
    {
        // act
        Func<Task> action = () => _tvMazeClient.Search.ShowSingleSearchAsync(query);

        // assert
        await Assert.ThrowsAnyAsync<ArgumentNullException>(action);
    }

    [Fact]
    public async Task PeopleSearchAsync_ValidParameter_Success()
    {
        var results = (await _tvMazeClient.Search.PeopleSearchAsync("mike vogel")).ToList();

        Assert.Contains(results, result => result.Person?.Id == 1);
    }

    [Fact]
    public async Task PeopleSearchAsync_NoMatch_ReturnsEmpty()
    {
        Assert.Empty(await _tvMazeClient.Search.PeopleSearchAsync("zzzzqqqxxxyyy"));
    }
}
