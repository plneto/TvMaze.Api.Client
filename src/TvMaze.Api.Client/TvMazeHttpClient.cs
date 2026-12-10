using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TvMaze.Api.Client.Configuration;
using TvMaze.Api.Client.Exceptions;

namespace TvMaze.Api.Client;

public class TvMazeHttpClient
{
    internal const string DefaultBaseUrl = "https://api.tvmaze.com/";

    private readonly HttpClient _httpClient;
    private readonly IRateLimitingStrategy _rateLimitingStrategy;
    private readonly AuthenticationHeaderValue? _authorization;
    private readonly string _baseUrl;

    /// <param name="httpClient">
    /// The client used to send requests. Requests go to its BaseAddress if it has one, otherwise to https://api.tvmaze.com/.
    /// </param>
    /// <param name="rateLimitingStrategy">How responses with status 429 (rate limited) are handled.</param>
    public TvMazeHttpClient(HttpClient httpClient, IRateLimitingStrategy rateLimitingStrategy)
        : this(httpClient, rateLimitingStrategy, null)
    {
    }

    /// <param name="authorization">
    /// Sent with every request (not set on <paramref name="httpClient"/>, so a shared client never carries it to other callers).
    /// </param>
    internal TvMazeHttpClient(HttpClient httpClient, IRateLimitingStrategy rateLimitingStrategy, AuthenticationHeaderValue? authorization)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _rateLimitingStrategy = rateLimitingStrategy ?? throw new ArgumentNullException(nameof(rateLimitingStrategy));
        _authorization = authorization;

        var baseUrl = httpClient.BaseAddress?.AbsoluteUri ?? DefaultBaseUrl;
        _baseUrl = baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/";
    }

    public async Task<T?> GetAsync<T>(string url, Func<T>? notFoundResponseHandler = null)
    {
        using var httpResponse = await SendAsync(HttpMethod.Get, url).ConfigureAwait(false);

        switch (httpResponse.StatusCode)
        {
            case HttpStatusCode.OK:
                return await ReadJsonAsync<T>(httpResponse.Content).ConfigureAwait(false);
            case HttpStatusCode.NotFound:
                var handler = notFoundResponseHandler ?? DefaultNotFoundResponseHandler<T>();
                return handler.Invoke();
            default:
                throw await CreateUnexpectedStatusExceptionAsync(httpResponse).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Sends a request and returns the response body on 200, or null on 404.
    /// </summary>
    internal async Task<T?> SendForObjectAsync<T>(HttpMethod method, string url, object? body = null)
        where T : class
    {
        using var httpResponse = await SendAsync(method, url, body).ConfigureAwait(false);

        return httpResponse.StatusCode switch
        {
            HttpStatusCode.OK => await ReadJsonAsync<T>(httpResponse.Content).ConfigureAwait(false),
            HttpStatusCode.NotFound => null,
            _ => throw await CreateUnexpectedStatusExceptionAsync(httpResponse).ConfigureAwait(false),
        };
    }

    /// <summary>
    /// Sends a request and returns true on 200, or false on 404.
    /// </summary>
    internal async Task<bool> SendForSuccessAsync(HttpMethod method, string url)
    {
        using var httpResponse = await SendAsync(method, url).ConfigureAwait(false);

        return httpResponse.StatusCode switch
        {
            HttpStatusCode.OK => true,
            HttpStatusCode.NotFound => false,
            _ => throw await CreateUnexpectedStatusExceptionAsync(httpResponse).ConfigureAwait(false),
        };
    }

    /// <summary>
    /// Sends a request; the caller handles the status code and disposes the response.
    /// </summary>
    internal Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, object? body = null)
    {
        var requestUri = new Uri(_baseUrl + url.TrimStart('/'));
        var json = body == null ? null : JsonSerializer.Serialize(body, body.GetType(), TvMazeJsonSerializerOptions.Default);

        // A request message can only be sent once, so every (re)try builds a new one.
        return _rateLimitingStrategy.ExecuteAsync(() =>
        {
            var request = new HttpRequestMessage(method, requestUri);
            if (_authorization != null)
            {
                request.Headers.Authorization = _authorization;
            }

            if (json != null)
            {
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            return _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        });
    }

    internal static async Task<T?> ReadJsonAsync<T>(HttpContent content)
    {
        if (content.Headers.ContentLength == 0)
        {
            return default;
        }

        using var stream = await content.ReadAsStreamAsync().ConfigureAwait(false);
        return await JsonSerializer.DeserializeAsync<T>(stream, TvMazeJsonSerializerOptions.Default).ConfigureAwait(false);
    }

    /// <summary>
    /// Builds the exception for an unexpected status, including TVmaze's error message if the body has one
    /// (e.g. "Invalid username or API key", or the validation errors of a 422).
    /// </summary>
    internal static async Task<UnexpectedResponseStatusException> CreateUnexpectedStatusExceptionAsync(HttpResponseMessage response)
    {
        string? body = null;
        try
        {
            body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is HttpRequestException or ObjectDisposedException)
        {
            // The status code alone still describes the failure.
        }

        var detail = ExtractErrorDetail(body);
        var message = detail == null
            ? $"Received unexpected response status \"{response.StatusCode}\"."
            : $"Received unexpected response status \"{response.StatusCode}\": {detail}";

        return new UnexpectedResponseStatusException(message, response.StatusCode, null, body);
    }

    private static string? ExtractErrorDetail(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(body!);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object
                && root.TryGetProperty("message", out var message)
                && message.ValueKind == JsonValueKind.String
                && !string.IsNullOrEmpty(message.GetString()))
            {
                return message.GetString();
            }

            // e.g. a 422 with field errors: {"vote": ["Vote must be no greater than 10."]}
            return root.ValueKind == JsonValueKind.Object ? body : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static Func<T?> DefaultNotFoundResponseHandler<T>()
    {
        var resultType = typeof(T);
        if (resultType.IsConstructedGenericType && resultType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
        {
            var emptyEnumerable = typeof(Enumerable)
                .GetMethod(nameof(Enumerable.Empty))
                ?.MakeGenericMethod(typeof(T).GenericTypeArguments[0])
                .Invoke(null, null);

            return () => (T?)emptyEnumerable;
        }

        return () => default;
    }
}
