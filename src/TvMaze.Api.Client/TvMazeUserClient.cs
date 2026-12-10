using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using TvMaze.Api.Client.Configuration;
using TvMaze.Api.Client.Endpoints.User;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client;

/// <inheritdoc />
public class TvMazeUserClient : ITvMazeUserClient
{
    private readonly TvMazeHttpClient _httpClient;

    /// <param name="username">The TVmaze username.</param>
    /// <param name="apiKey">
    /// The user's API key, from https://www.tvmaze.com/dashboard, or obtained with <see cref="TvMazeAuthClient"/>.
    /// </param>
    public TvMazeUserClient(string username, string apiKey)
        : this(username, apiKey, new HttpClient(), null)
    {
    }

    /// <param name="username">The TVmaze username.</param>
    /// <param name="apiKey">The user's API key.</param>
    /// <param name="httpClient">
    /// The client used to send requests. The credentials are added to each request, not to this client, so it can be
    /// shared. Requests go to its BaseAddress if it has one, otherwise to https://api.tvmaze.com/.
    /// </param>
    /// <param name="rateLimitingStrategy">How rate-limited (429) responses are handled; by default they throw.</param>
    public TvMazeUserClient(string username, string apiKey, HttpClient httpClient, IRateLimitingStrategy? rateLimitingStrategy = null)
    {
        if (string.IsNullOrEmpty(username))
        {
            throw new ArgumentNullException(nameof(username));
        }

        if (string.IsNullOrEmpty(apiKey))
        {
            throw new ArgumentNullException(nameof(apiKey));
        }

        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{apiKey}"));
        _httpClient = new TvMazeHttpClient(
            httpClient ?? throw new ArgumentNullException(nameof(httpClient)),
            rateLimitingStrategy ?? new ThrowExceptionRateLimitingStrategy(),
            new AuthenticationHeaderValue("Basic", credentials));

        MarkedEpisodes = new MarkedEpisodesEndpoint(_httpClient);
        Follows = new FollowsEndpoint(_httpClient);
        Tags = new TagsEndpoint(_httpClient);
        Votes = new VotesEndpoint(_httpClient);
        Scrobble = new ScrobbleEndpoint(_httpClient);
    }

    public IMarkedEpisodesEndpoint MarkedEpisodes { get; }

    public IFollowsEndpoint Follows { get; }

    public ITagsEndpoint Tags { get; }

    public IVotesEndpoint Votes { get; }

    public IScrobbleEndpoint Scrobble { get; }

    /// <inheritdoc />
    public async Task<PremiumLevel?> ValidateCredentialsAsync()
    {
        using var response = await _httpClient.SendAsync(HttpMethod.Get, "v1/auth/validate").ConfigureAwait(false);

        switch (response.StatusCode)
        {
            case HttpStatusCode.OK:
                var result = await TvMazeHttpClient.ReadJsonAsync<ValidateResponse>(response.Content).ConfigureAwait(false);
                return result?.Premium ?? PremiumLevel.None;
            case HttpStatusCode.Unauthorized:
                return null;
            default:
                throw await TvMazeHttpClient.CreateUnexpectedStatusExceptionAsync(response).ConfigureAwait(false);
        }
    }
}
