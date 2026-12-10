using System.Net;
using TvMaze.Api.Client.Exceptions;
using TvMaze.Api.Client.Models.User;
using Xunit;

namespace TvMaze.Api.Client.Integration.Tests;

/// <summary>
/// The user API needs a TVmaze account. Without one these tests still check, against the live API, that requests
/// reach the /v1 endpoints with Basic credentials and that rejected credentials are reported correctly.
/// Set TVMAZE_USERNAME and TVMAZE_API_KEY to also run the read-only tests against a real account.
/// </summary>
public class UserApiIntegrationTests
{
    private static readonly string Username = Environment.GetEnvironmentVariable("TVMAZE_USERNAME");
    private static readonly string ApiKey = Environment.GetEnvironmentVariable("TVMAZE_API_KEY");

    private readonly ITvMazeUserClient _invalidClient = TestClient.CreateUserClient("tvmaze-api-client-tests", "not-a-real-api-key");

    [Fact]
    public async Task ValidateCredentials_InvalidCredentials_ReturnsNull()
    {
        Assert.Null(await _invalidClient.ValidateCredentialsAsync());
    }

    [Fact]
    public async Task PremiumEndpoint_InvalidCredentials_ThrowsUnauthorizedWithMessage()
    {
        var ex = await Assert.ThrowsAsync<UnexpectedResponseStatusException>(() => _invalidClient.Tags.GetTagsAsync());

        Assert.Equal(HttpStatusCode.Unauthorized, ex.HttpResponseStatusCode);
        Assert.Contains("Invalid username or API key", ex.Message);
    }

    [Fact]
    public async Task ScrobbleEndpoint_InvalidCredentials_ThrowsUnauthorized()
    {
        var ex = await Assert.ThrowsAsync<UnexpectedResponseStatusException>(() => _invalidClient.Scrobble.GetShowScrobblesAsync(1));

        Assert.Equal(HttpStatusCode.Unauthorized, ex.HttpResponseStatusCode);
    }

    [Fact]
    public async Task ValidateCredentials_RealAccount_ReturnsPremiumLevel()
    {
        var client = RealAccountClient();

        Assert.NotNull(await client.ValidateCredentialsAsync());
    }

    [Fact]
    public async Task ReadOnlyEndpoints_RealAccount_Succeed()
    {
        var client = RealAccountClient();

        // Scrobbling works for every account; the rest needs premium.
        await client.Scrobble.GetShowScrobblesAsync(1, embedEpisode: true);

        if (await client.ValidateCredentialsAsync() is PremiumLevel.None)
        {
            return;
        }

        await client.MarkedEpisodes.GetMarkedEpisodesAsync();
        await client.Follows.GetFollowedShowsAsync(embedShow: true);
        await client.Follows.GetFollowedPeopleAsync();
        await client.Follows.GetFollowedNetworksAsync();
        await client.Follows.GetFollowedWebChannelsAsync();
        var tags = (await client.Tags.GetTagsAsync()).ToList();
        if (tags.Count > 0)
        {
            await client.Tags.GetTaggedShowsAsync(tags[0].Id, embedShow: true);
        }

        await client.Votes.GetShowVotesAsync(embedShow: true);
        await client.Votes.GetEpisodeVotesAsync();
    }

    private static ITvMazeUserClient RealAccountClient()
    {
        Assert.SkipWhen(
            string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(ApiKey),
            "Set TVMAZE_USERNAME and TVMAZE_API_KEY to run the user API tests against a real account.");

        return TestClient.CreateUserClient(Username, ApiKey);
    }
}
