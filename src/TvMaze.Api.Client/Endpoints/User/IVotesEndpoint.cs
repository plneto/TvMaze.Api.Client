using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

/// <summary>
/// The user's votes (1 to 10) for shows and episodes (premium).
/// "Get" methods return null if there is no vote; "VoteFor" methods return null if the show or episode does not exist;
/// "Remove" methods return false if there was no vote.
/// https://static.tvmaze.com/apidoc/#/voted_shows
/// </summary>
public interface IVotesEndpoint
{
    Task<IEnumerable<ShowVote>> GetShowVotesAsync(bool embedShow = false);

    Task<ShowVote?> GetShowVoteAsync(int showId);

    Task<ShowVote?> VoteForShowAsync(int showId, int vote);

    Task<bool> RemoveShowVoteAsync(int showId);

    Task<IEnumerable<EpisodeVote>> GetEpisodeVotesAsync();

    Task<EpisodeVote?> GetEpisodeVoteAsync(int episodeId);

    Task<EpisodeVote?> VoteForEpisodeAsync(int episodeId, int vote);

    Task<bool> RemoveEpisodeVoteAsync(int episodeId);
}
