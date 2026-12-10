using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

/// <summary>
/// Shows, people, networks and web channels the user follows (premium).
/// "Get" methods return null if the item is not followed; "Follow" methods return null if the item does not exist;
/// "Unfollow" methods return false if the item was not followed.
/// https://static.tvmaze.com/apidoc/#/followed_shows
/// </summary>
public interface IFollowsEndpoint
{
    Task<IEnumerable<ShowFollow>> GetFollowedShowsAsync(bool embedShow = false);

    Task<ShowFollow?> GetFollowedShowAsync(int showId);

    Task<ShowFollow?> FollowShowAsync(int showId);

    Task<bool> UnfollowShowAsync(int showId);

    Task<IEnumerable<PersonFollow>> GetFollowedPeopleAsync(bool embedPerson = false);

    Task<PersonFollow?> GetFollowedPersonAsync(int personId);

    Task<PersonFollow?> FollowPersonAsync(int personId);

    Task<bool> UnfollowPersonAsync(int personId);

    Task<IEnumerable<NetworkFollow>> GetFollowedNetworksAsync(bool embedNetwork = false);

    Task<NetworkFollow?> GetFollowedNetworkAsync(int networkId);

    Task<NetworkFollow?> FollowNetworkAsync(int networkId);

    Task<bool> UnfollowNetworkAsync(int networkId);

    Task<IEnumerable<WebChannelFollow>> GetFollowedWebChannelsAsync(bool embedWebChannel = false);

    Task<WebChannelFollow?> GetFollowedWebChannelAsync(int webChannelId);

    Task<WebChannelFollow?> FollowWebChannelAsync(int webChannelId);

    Task<bool> UnfollowWebChannelAsync(int webChannelId);
}
