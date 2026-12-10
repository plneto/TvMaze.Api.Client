using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using TvMaze.Api.Client.Extensions;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

public class ScrobbleEndpoint : IScrobbleEndpoint
{
    private readonly TvMazeHttpClient _httpClient;

    public ScrobbleEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<MarkedEpisode>> GetShowScrobblesAsync(int showId, MarkType? type = null, bool embedEpisode = false)
    {
        Guard.Id(showId, nameof(showId));

        var url = $"v1/scrobble/shows/{showId}";
        if (type.HasValue)
        {
            url = url.AppendQueryParam("type", (int)type.Value);
        }

        return await _httpClient.GetAsync<IEnumerable<MarkedEpisode>>(url.AppendEmbed(embedEpisode, "episode")) ?? [];
    }

    /// <inheritdoc />
    public Task<MarkedEpisode?> ScrobbleEpisodeAsync(int episodeId, MarkType type, DateTimeOffset? markedAt = null)
    {
        Guard.Id(episodeId, nameof(episodeId));
        return _httpClient.SendForObjectAsync<MarkedEpisode>(HttpMethod.Put, $"v1/scrobble/episodes/{episodeId}", new MarkRequest(type, markedAt));
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<BulkResponseItem>> ScrobbleEpisodesAsync(IEnumerable<EpisodeScrobble> episodes)
    {
        var body = ToList(episodes, nameof(episodes)).Select(e => new EpisodeScrobbleRequest(e)).ToList();
        return SendBulkAsync("v1/scrobble/episodes", body);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<BulkResponseItem>> ScrobbleShowEpisodesAsync(ShowReference show, IEnumerable<ShowEpisodeScrobble> episodes)
    {
        if (show == null)
        {
            throw new ArgumentNullException(nameof(show));
        }

        var body = ToList(episodes, nameof(episodes)).Select(e => new ShowEpisodeScrobbleRequest(e)).ToList();
        return SendBulkAsync("v1/scrobble/shows".AppendQueryParam(show.ParameterName, show.Value), body);
    }

    private async Task<IReadOnlyList<BulkResponseItem>> SendBulkAsync(string url, object body)
    {
        using var response = await _httpClient.SendAsync(HttpMethod.Post, url, body).ConfigureAwait(false);

        // 200: all items succeeded, 207: some did, 422: none did. Each item carries its own status code.
        if (response.StatusCode is HttpStatusCode.OK or (HttpStatusCode)207 or (HttpStatusCode)422)
        {
            var items = await TvMazeHttpClient.ReadJsonAsync<List<BulkResponseItem>>(response.Content).ConfigureAwait(false);
            if (items != null)
            {
                return items;
            }
        }

        throw await TvMazeHttpClient.CreateUnexpectedStatusExceptionAsync(response).ConfigureAwait(false);
    }

    private static List<T> ToList<T>(IEnumerable<T> items, string name)
    {
        var list = items?.ToList() ?? throw new ArgumentNullException(name);
        if (list.Count == 0)
        {
            throw new ArgumentException("At least one episode is required.", name);
        }

        if (list.Any(item => item == null))
        {
            throw new ArgumentException("Episodes must not be null.", name);
        }

        return list;
    }
}
