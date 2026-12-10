using Flurl.Http.Testing;
using TvMaze.Api.Client.Configuration;
using TvMaze.Api.Client.Constants;
using TvMaze.Api.Client.Exceptions;
using Xunit;

namespace TvMaze.Api.Client.Tests;

public class RateLimitingStrategyTests : IDisposable
{
    private readonly HttpTest _httpTest;

    public RateLimitingStrategyTests()
    {
        _httpTest = new HttpTest();
        _httpTest.RespondWith(string.Empty, HttpStatusCodes.TooManyAttempts);
    }
        
    [Fact]
    public async Task ThrowExceptionRateLimitingStrategy()
    {
        // arrange
        var strategy = new ThrowExceptionRateLimitingStrategy();
        var tvMazeClient = new TvMazeClient(new HttpClient(), strategy);
        var beforeCount = _httpTest.CallLog.Count;

        // act
        Func<Task> action = async () =>
        {
            await tvMazeClient.Shows.GetShowMainInformationAsync(1);
        };

        // assert
        await Assert.ThrowsAnyAsync<UnexpectedResponseStatusException>(action);
        Assert.Equal(beforeCount + 1, _httpTest.CallLog.Count);
    }

    [Fact]
    public async Task RetryRateLimitingStrategy()
    {
        // arrange
        const int expectedRetries = 5;
        var strategy = new RetryRateLimitingStrategy(expectedRetries, TimeSpan.FromMilliseconds(1));
        var tvMazeClient = new TvMazeClient(new HttpClient(), strategy);
        var beforeCount = _httpTest.CallLog.Count;

        // act
        Func<Task> action = async () =>
        {
            await tvMazeClient.Shows.GetShowMainInformationAsync(1);
        };

        // assert
        await Assert.ThrowsAnyAsync<UnexpectedResponseStatusException>(action);
        Assert.Equal(beforeCount + expectedRetries + 1, _httpTest.CallLog.Count);
    }

    public void Dispose()
    {
        _httpTest?.Dispose();
    }
}