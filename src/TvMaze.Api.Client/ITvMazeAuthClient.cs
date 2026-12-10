using System;
using System.Threading;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client;

/// <summary>
/// Gets a user's API key without asking for their password: the user confirms the request by email,
/// or on TVmaze if they are logged in there. Use the key with <see cref="TvMazeUserClient"/>.
/// https://static.tvmaze.com/apidoc/#/auth
/// </summary>
public interface ITvMazeAuthClient
{
    /// <summary>
    /// Starts an authentication request for the user with this email address.
    /// </summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="emailConfirmation">
    /// Email the user a confirmation link. Set to false to send the user to <see cref="AuthenticationRequest.ConfirmUrl"/> instead.
    /// </param>
    /// <exception cref="Exceptions.UnexpectedResponseStatusException">
    /// 404 if no user has this email address, 401 if the address is not confirmed, 429 if requests are started too quickly.
    /// </exception>
    Task<AuthenticationRequest> StartAuthenticationAsync(string email, bool emailConfirmation = true);

    /// <summary>
    /// Checks once whether the user confirmed the request. TVmaze returns the API key only once, and allows polling
    /// at most every 10 seconds.
    /// </summary>
    Task<AuthenticationPollResult> PollAuthenticationAsync(string token);

    /// <summary>
    /// Polls every <paramref name="pollInterval"/> (default and minimum 10 seconds) until the user confirms the request.
    /// </summary>
    /// <returns>The confirmed result, with the API key and username.</returns>
    /// <exception cref="InvalidOperationException">The request does not exist (anymore).</exception>
    /// <exception cref="OperationCanceledException">The cancellation token was cancelled, e.g. after a timeout.</exception>
    Task<AuthenticationPollResult> WaitForConfirmationAsync(string token, TimeSpan? pollInterval = null, CancellationToken cancellationToken = default);
}
