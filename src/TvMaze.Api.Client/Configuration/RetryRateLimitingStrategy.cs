using System;
using System.Net.Http;
using System.Threading.Tasks;
using TvMaze.Api.Client.Constants;

namespace TvMaze.Api.Client.Configuration;

/// <summary>
/// This implementation will retry the request multiple times, if a rate limit is encountered.
/// </summary>
public class RetryRateLimitingStrategy : IRateLimitingStrategy
{
    private const int DefaultRetries = 5;
    private static readonly TimeSpan DefaultRetryInterval = TimeSpan.FromSeconds(3);

    private readonly int _retries;
    private readonly TimeSpan _retryInterval;

    /// <summary>
    /// Creates an instance with reasonable default values for the rate limits described by the API.
    /// </summary>
    public RetryRateLimitingStrategy()
        : this(DefaultRetries, DefaultRetryInterval)
    {
    }

    /// <summary>
    /// Creates an instance that uses the provided configuration values for retrying.
    /// </summary>
    /// <param name="retries">How many times a rate-limited request is retried.</param>
    /// <param name="retryInterval">How long to wait before each retry.</param>
    public RetryRateLimitingStrategy(int retries, TimeSpan retryInterval)
    {
        if (retries < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(retries), retries, "Must not be negative.");
        }

        if (retryInterval < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(retryInterval), retryInterval, "Must not be negative.");
        }

        _retries = retries;
        _retryInterval = retryInterval;
    }

    /// <inheritdoc />
    public async Task<HttpResponseMessage> ExecuteAsync(Func<Task<HttpResponseMessage>> action)
    {
        for (var attempt = 0; ; attempt++)
        {
            var response = await action().ConfigureAwait(false);
            if ((int)response.StatusCode != HttpStatusCodes.TooManyAttempts || attempt >= _retries)
            {
                // After the last retry the 429 response is returned and reported by the caller.
                return response;
            }

            response.Dispose();
            await Task.Delay(_retryInterval).ConfigureAwait(false);
        }
    }
}
