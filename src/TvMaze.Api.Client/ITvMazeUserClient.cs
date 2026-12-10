using System.Threading.Tasks;
using TvMaze.Api.Client.Endpoints.User;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client;

/// <summary>
/// The TVmaze user API (https://static.tvmaze.com/apidoc/), on behalf of one user. Most endpoints need a premium
/// account; scrobbling works for every user. Users can only access their own data.
/// </summary>
public interface ITvMazeUserClient
{
    IMarkedEpisodesEndpoint MarkedEpisodes { get; }

    IFollowsEndpoint Follows { get; }

    ITagsEndpoint Tags { get; }

    IVotesEndpoint Votes { get; }

    IScrobbleEndpoint Scrobble { get; }

    /// <summary>
    /// Checks the username and API key.
    /// </summary>
    /// <returns>The user's premium level, or null if the credentials are not valid.</returns>
    Task<PremiumLevel?> ValidateCredentialsAsync();
}
