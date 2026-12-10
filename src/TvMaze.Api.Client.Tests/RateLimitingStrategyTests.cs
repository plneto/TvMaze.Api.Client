using TvMaze.Api.Client.Tests.Fakes;
using TvMaze.Api.Client.Configuration;
using TvMaze.Api.Client.Constants;
using TvMaze.Api.Client.Exceptions;
using Xunit;

namespace TvMaze.Api.Client.Tests;

public class RateLimitingStrategyTests
{
    private readonly FakeHttpMessageHandler _handler;

    public RateLimitingStrategyTests()
    {
        _handler = new FakeHttpMessageHandler();
        _handler.RespondWith(string.Empty, HttpStatusCodes.TooManyAttempts);
    }
        
    [Fact]
    public async Task ThrowExceptionRateLimitingStrategy()
    {
        // arrange
        var strategy = new ThrowExceptionRateLimitingStrategy();
        var tvMazeClient = new TvMazeClient(new HttpClient(_handler), strategy);
        var beforeCount = _handler.Requests.Count;

        // act
        Func<Task> action = async () =>
        {
            await tvMazeClient.Shows.GetShowMainInformationAsync(1);
        };

        // assert
        await Assert.ThrowsAnyAsync<UnexpectedResponseStatusException>(action);
        Assert.Equal(beforeCount + 1, _handler.Requests.Count);
    }

    [Fact]
    public async Task RetryRateLimitingStrategy()
    {
        // arrange
        const int expectedRetries = 5;
        var strategy = new RetryRateLimitingStrategy(expectedRetries, TimeSpan.FromMilliseconds(1));
        var tvMazeClient = new TvMazeClient(new HttpClient(_handler), strategy);
        var beforeCount = _handler.Requests.Count;

        // act
        Func<Task> action = async () =>
        {
            await tvMazeClient.Shows.GetShowMainInformationAsync(1);
        };

        // assert
        await Assert.ThrowsAnyAsync<UnexpectedResponseStatusException>(action);
        Assert.Equal(beforeCount + expectedRetries + 1, _handler.Requests.Count);
    }
}