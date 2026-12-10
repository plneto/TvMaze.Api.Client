using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

/// <summary>
/// Marking episodes as watched or acquired, e.g. from a media player. Unlike the other user endpoints,
/// these work for every TVmaze user, not only premium ones.
/// https://static.tvmaze.com/apidoc/#/scrobbling
/// </summary>
public interface IScrobbleEndpoint
{
    /// <summary>List the marked episodes of a show.</summary>
    /// <param name="showId">The show ID.</param>
    /// <param name="type">Only episodes marked this way.</param>
    /// <param name="embedEpisode">Include the full episodes.</param>
    Task<IEnumerable<MarkedEpisode>> GetShowScrobblesAsync(int showId, MarkType? type = null, bool embedEpisode = false);

    /// <summary>Mark one episode by its ID.</summary>
    /// <returns>The marked episode, or null if the episode does not exist.</returns>
    Task<MarkedEpisode?> ScrobbleEpisodeAsync(int episodeId, MarkType type, DateTimeOffset? markedAt = null);

    /// <summary>Mark several episodes by their IDs.</summary>
    /// <returns>One result per episode, in the same order; check <see cref="BulkResponseItem.IsSuccess"/>.</returns>
    Task<IReadOnlyList<BulkResponseItem>> ScrobbleEpisodesAsync(IEnumerable<EpisodeScrobble> episodes);

    /// <summary>Mark several episodes of a show, by season and episode number or by air date.</summary>
    /// <returns>One result per episode, in the same order; check <see cref="BulkResponseItem.IsSuccess"/>.</returns>
    Task<IReadOnlyList<BulkResponseItem>> ScrobbleShowEpisodesAsync(ShowReference show, IEnumerable<ShowEpisodeScrobble> episodes);
}
