using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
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
    private readonly string _baseUrl;

    /// <param name="httpClient">
    /// The client used to send requests. Requests go to its BaseAddress if it has one, otherwise to https://api.tvmaze.com/.
    /// </param>
    /// <param name="rateLimitingStrategy">How responses with status 429 (rate limited) are handled.</param>
    public TvMazeHttpClient(HttpClient httpClient, IRateLimitingStrategy rateLimitingStrategy)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _rateLimitingStrategy = rateLimitingStrategy ?? throw new ArgumentNullException(nameof(rateLimitingStrategy));

        var baseUrl = httpClient.BaseAddress?.AbsoluteUri ?? DefaultBaseUrl;
        _baseUrl = baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/";
    }

    public async Task<T?> GetAsync<T>(string url, Func<T>? notFoundResponseHandler = null)
    {
        var requestUri = new Uri(_baseUrl + url.TrimStart('/'));

        using var httpResponse = await _rateLimitingStrategy
            .ExecuteAsync(() => _httpClient.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead))
            .ConfigureAwait(false);

        switch (httpResponse.StatusCode)
        {
            case HttpStatusCode.OK:
                return await ReadJsonAsync<T>(httpResponse.Content).ConfigureAwait(false);
            case HttpStatusCode.NotFound:
                var handler = notFoundResponseHandler ?? DefaultNotFoundResponseHandler<T>();
                return handler.Invoke();
            default:
                throw new UnexpectedResponseStatusException(httpResponse.StatusCode);
        }
    }

    private static async Task<T?> ReadJsonAsync<T>(HttpContent content)
    {
        if (content.Headers.ContentLength == 0)
        {
            return default;
        }

        using var stream = await content.ReadAsStreamAsync().ConfigureAwait(false);
        return await JsonSerializer.DeserializeAsync<T>(stream, TvMazeJsonSerializerOptions.Default).ConfigureAwait(false);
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
