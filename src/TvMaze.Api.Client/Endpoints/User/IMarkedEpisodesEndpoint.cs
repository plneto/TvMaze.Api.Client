using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

/// <summary>
/// Episodes the user marked as watched, acquired or skipped (premium).
/// https://static.tvmaze.com/apidoc/#/marked_episodes
/// </summary>
public interface IMarkedEpisodesEndpoint
{
    /// <summary>List the marked episodes, optionally only those of one show.</summary>
    Task<IEnumerable<MarkedEpisode>> GetMarkedEpisodesAsync(int? showId = null);

    /// <summary>Get how an episode is marked, or null if it is not marked.</summary>
    Task<MarkedEpisode?> GetMarkedEpisodeAsync(int episodeId);

    /// <summary>Mark an episode.</summary>
    /// <param name="episodeId">The episode ID.</param>
    /// <param name="type">How to mark the episode.</param>
    /// <param name="markedAt">When the user watched the episode; null to let TVmaze decide.</param>
    /// <returns>The marked episode, or null if the episode does not exist.</returns>
    Task<MarkedEpisode?> MarkEpisodeAsync(int episodeId, MarkType type, DateTimeOffset? markedAt = null);

    /// <summary>Unmark an episode.</summary>
    /// <returns>True if the episode was unmarked, false if it was not marked.</returns>
    Task<bool> UnmarkEpisodeAsync(int episodeId);
}
