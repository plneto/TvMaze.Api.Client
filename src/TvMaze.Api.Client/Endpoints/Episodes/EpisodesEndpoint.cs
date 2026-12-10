using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Endpoints.Episodes;

public class EpisodesEndpoint : IEpisodesEndpoint
{
    private readonly TvMazeHttpClient _httpClient;

    public EpisodesEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public Task<Episode?> GetEpisodeMainInformationAsync(int episodeId, EpisodeEmbeddingFlags embeddings)
    {
        if (episodeId <= 0)
        {
            throw new ArgumentException(nameof(episodeId));
        }

        return _httpClient.GetAsync<Episode>(EpisodeEmbeddings.AddQueryStringToUrl($"episodes/{episodeId}", embeddings));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Cast>> GetEpisodeGuestCastAsync(int episodeId)
    {
        if (episodeId <= 0)
        {
            throw new ArgumentException(nameof(episodeId));
        }

        var response = await _httpClient.GetAsync<IEnumerable<Cast>>($"episodes/{episodeId}/guestcast");
        return response ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<GuestCrew>> GetEpisodeGuestCrewAsync(int episodeId)
    {
        if (episodeId <= 0)
        {
            throw new ArgumentException(nameof(episodeId));
        }

        var response = await _httpClient.GetAsync<IEnumerable<GuestCrew>>($"episodes/{episodeId}/guestcrew");
        return response ?? [];
    }
}