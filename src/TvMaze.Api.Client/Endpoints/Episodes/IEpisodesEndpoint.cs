using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Endpoints.Episodes;

public interface IEpisodesEndpoint
{
    /// <summary>
    /// Retrieve all primary information for a given episode.
    ///
    /// https://www.tvmaze.com/api#episode-main-information
    /// </summary>
    /// <param name="episodeId">The episode ID</param>
    /// <param name="embeddings">Defines, which additional information should be returned with the request.</param>
    /// <returns>Returns the episode information</returns>
    Task<Episode?> GetEpisodeMainInformationAsync(int episodeId, EpisodeEmbeddingFlags embeddings = EpisodeEmbeddingFlags.None);

    /// <summary>
    /// Retrieve the guest cast of an episode: people who are not in the show's main cast.
    ///
    /// https://www.tvmaze.com/api#episode-guest-cast
    /// </summary>
    /// <param name="episodeId">The episode ID</param>
    /// <returns>Returns the guest cast, or an empty list if there is no episode with this ID.</returns>
    Task<IEnumerable<Cast>> GetEpisodeGuestCastAsync(int episodeId);

    /// <summary>
    /// Retrieve the guest crew of an episode: people who are not in the show's main crew.
    ///
    /// https://www.tvmaze.com/api#episode-guest-crew
    /// </summary>
    /// <param name="episodeId">The episode ID</param>
    /// <returns>Returns the guest crew, or an empty list if there is no episode with this ID.</returns>
    Task<IEnumerable<GuestCrew>> GetEpisodeGuestCrewAsync(int episodeId);
}