using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using TvMaze.Api.Client.Extensions;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

public class MarkedEpisodesEndpoint : IMarkedEpisodesEndpoint
{
    private readonly TvMazeHttpClient _httpClient;

    public MarkedEpisodesEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<MarkedEpisode>> GetMarkedEpisodesAsync(int? showId = null)
    {
        var url = "v1/user/episodes";
        if (showId.HasValue)
        {
            Guard.Id(showId.Value, nameof(showId));
            url = url.AppendQueryParam("show_id", showId.Value);
        }

        return await _httpClient.GetAsync<IEnumerable<MarkedEpisode>>(url) ?? [];
    }

    /// <inheritdoc />
    public Task<MarkedEpisode?> GetMarkedEpisodeAsync(int episodeId)
    {
        Guard.Id(episodeId, nameof(episodeId));
        return _httpClient.GetAsync<MarkedEpisode>($"v1/user/episodes/{episodeId}");
    }

    /// <inheritdoc />
    public Task<MarkedEpisode?> MarkEpisodeAsync(int episodeId, MarkType type, DateTimeOffset? markedAt = null)
    {
        Guard.Id(episodeId, nameof(episodeId));
        return _httpClient.SendForObjectAsync<MarkedEpisode>(HttpMethod.Put, $"v1/user/episodes/{episodeId}", new MarkRequest(type, markedAt));
    }

    /// <inheritdoc />
    public Task<bool> UnmarkEpisodeAsync(int episodeId)
    {
        Guard.Id(episodeId, nameof(episodeId));
        return _httpClient.SendForSuccessAsync(HttpMethod.Delete, $"v1/user/episodes/{episodeId}");
    }
}
