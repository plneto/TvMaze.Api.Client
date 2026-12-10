using TvMaze.Api.Client.Configuration;
using Xunit.Sdk;
using Xunit.v3;

// TVmaze allows about 20 calls per 10 seconds per IP and may block IPs that keep many
// connections open, so the tests run one at a time over a single shared connection pool.
[assembly: Parallelization(Mode = ParallelMode.None)]

namespace TvMaze.Api.Client.Integration.Tests;

internal static class TestClient
{
    private static readonly HttpClient HttpClient = new();

    public static ITvMazeClient Create() => new TvMazeClient(HttpClient, new RetryRateLimitingStrategy());

    public static ITvMazeUserClient CreateUserClient(string username, string apiKey) =>
        new TvMazeUserClient(username, apiKey, HttpClient, new RetryRateLimitingStrategy());
}
