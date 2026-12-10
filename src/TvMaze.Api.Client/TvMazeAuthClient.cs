using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TvMaze.Api.Client.Configuration;
using TvMaze.Api.Client.Endpoints.User;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client;

/// <inheritdoc />
public class TvMazeAuthClient : ITvMazeAuthClient
{
    private static readonly TimeSpan MinimumPollInterval = TimeSpan.FromSeconds(10);

    private readonly TvMazeHttpClient _httpClient;

    public TvMazeAuthClient()
        : this(new HttpClient())
    {
    }

    /// <param name="httpClient">
    /// The client used to send requests. Requests go to its BaseAddress if it has one, otherwise to https://api.tvmaze.com/.
    /// </param>
    /// <param name="rateLimitingStrategy">How rate-limited (429) responses are handled; by default they throw.</param>
    public TvMazeAuthClient(HttpClient httpClient, IRateLimitingStrategy? rateLimitingStrategy = null)
    {
        _httpClient = new TvMazeHttpClient(
            httpClient ?? throw new ArgumentNullException(nameof(httpClient)),
            rateLimitingStrategy ?? new ThrowExceptionRateLimitingStrategy());
    }

    /// <inheritdoc />
    public async Task<AuthenticationRequest> StartAuthenticationAsync(string email, bool emailConfirmation = true)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentNullException(nameof(email));
        }

        using var response = await _httpClient
            .SendAsync(HttpMethod.Post, "v1/auth/start", new AuthStartRequest(email, emailConfirmation))
            .ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.OK)
        {
            var request = await TvMazeHttpClient.ReadJsonAsync<AuthenticationRequest>(response.Content).ConfigureAwait(false);
            if (request?.Token != null)
            {
                return request;
            }
        }

        throw await TvMazeHttpClient.CreateUnexpectedStatusExceptionAsync(response).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<AuthenticationPollResult> PollAuthenticationAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentNullException(nameof(token));
        }

        using var response = await _httpClient
            .SendAsync(HttpMethod.Post, "v1/auth/poll", new AuthPollRequest(token))
            .ConfigureAwait(false);

        switch (response.StatusCode)
        {
            case HttpStatusCode.OK:
                var result = await TvMazeHttpClient.ReadJsonAsync<AuthenticationPollResult>(response.Content).ConfigureAwait(false)
                             ?? new AuthenticationPollResult();
                result.Status = AuthenticationPollStatus.Confirmed;
                return result;
            case HttpStatusCode.Forbidden:
                return new AuthenticationPollResult { Status = AuthenticationPollStatus.Pending };
            case HttpStatusCode.NotFound:
                return new AuthenticationPollResult { Status = AuthenticationPollStatus.NotFound };
            default:
                throw await TvMazeHttpClient.CreateUnexpectedStatusExceptionAsync(response).ConfigureAwait(false);
        }
    }

    /// <inheritdoc />
    public async Task<AuthenticationPollResult> WaitForConfirmationAsync(string token, TimeSpan? pollInterval = null, CancellationToken cancellationToken = default)
    {
        var interval = pollInterval.HasValue && pollInterval.Value > MinimumPollInterval ? pollInterval.Value : MinimumPollInterval;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var result = await PollAuthenticationAsync(token).ConfigureAwait(false);
            switch (result.Status)
            {
                case AuthenticationPollStatus.Confirmed:
                    return result;
                case AuthenticationPollStatus.NotFound:
                    throw new InvalidOperationException(
                        "The authentication request was not found: the token is invalid, or its API key was already returned.");
            }

            await Task.Delay(interval, cancellationToken).ConfigureAwait(false);
        }
    }
}
