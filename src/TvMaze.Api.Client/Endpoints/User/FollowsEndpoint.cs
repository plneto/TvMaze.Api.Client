using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using TvMaze.Api.Client.Extensions;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

public class FollowsEndpoint : IFollowsEndpoint
{
    private readonly TvMazeHttpClient _httpClient;

    public FollowsEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<IEnumerable<ShowFollow>> GetFollowedShowsAsync(bool embedShow = false) => List<ShowFollow>("shows", embedShow, "show");

    public Task<ShowFollow?> GetFollowedShowAsync(int showId) => Get<ShowFollow>("shows", showId, nameof(showId));

    public Task<ShowFollow?> FollowShowAsync(int showId) => Follow<ShowFollow>("shows", showId, nameof(showId));

    public Task<bool> UnfollowShowAsync(int showId) => Unfollow("shows", showId, nameof(showId));

    public Task<IEnumerable<PersonFollow>> GetFollowedPeopleAsync(bool embedPerson = false) => List<PersonFollow>("people", embedPerson, "person");

    public Task<PersonFollow?> GetFollowedPersonAsync(int personId) => Get<PersonFollow>("people", personId, nameof(personId));

    public Task<PersonFollow?> FollowPersonAsync(int personId) => Follow<PersonFollow>("people", personId, nameof(personId));

    public Task<bool> UnfollowPersonAsync(int personId) => Unfollow("people", personId, nameof(personId));

    public Task<IEnumerable<NetworkFollow>> GetFollowedNetworksAsync(bool embedNetwork = false) => List<NetworkFollow>("networks", embedNetwork, "network");

    public Task<NetworkFollow?> GetFollowedNetworkAsync(int networkId) => Get<NetworkFollow>("networks", networkId, nameof(networkId));

    public Task<NetworkFollow?> FollowNetworkAsync(int networkId) => Follow<NetworkFollow>("networks", networkId, nameof(networkId));

    public Task<bool> UnfollowNetworkAsync(int networkId) => Unfollow("networks", networkId, nameof(networkId));

    public Task<IEnumerable<WebChannelFollow>> GetFollowedWebChannelsAsync(bool embedWebChannel = false) => List<WebChannelFollow>("webchannels", embedWebChannel, "webchannel");

    public Task<WebChannelFollow?> GetFollowedWebChannelAsync(int webChannelId) => Get<WebChannelFollow>("webchannels", webChannelId, nameof(webChannelId));

    public Task<WebChannelFollow?> FollowWebChannelAsync(int webChannelId) => Follow<WebChannelFollow>("webchannels", webChannelId, nameof(webChannelId));

    public Task<bool> UnfollowWebChannelAsync(int webChannelId) => Unfollow("webchannels", webChannelId, nameof(webChannelId));

    private async Task<IEnumerable<T>> List<T>(string kind, bool embed, string embedName) =>
        await _httpClient.GetAsync<IEnumerable<T>>($"v1/user/follows/{kind}".AppendEmbed(embed, embedName)) ?? [];

    private Task<T?> Get<T>(string kind, int id, string idName)
        where T : class
    {
        Guard.Id(id, idName);
        return _httpClient.GetAsync<T>($"v1/user/follows/{kind}/{id}");
    }

    private Task<T?> Follow<T>(string kind, int id, string idName)
        where T : class
    {
        Guard.Id(id, idName);
        return _httpClient.SendForObjectAsync<T>(HttpMethod.Put, $"v1/user/follows/{kind}/{id}");
    }

    private Task<bool> Unfollow(string kind, int id, string idName)
    {
        Guard.Id(id, idName);
        return _httpClient.SendForSuccessAsync(HttpMethod.Delete, $"v1/user/follows/{kind}/{id}");
    }
}
