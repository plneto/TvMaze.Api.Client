using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using TvMaze.Api.Client.Extensions;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

public class VotesEndpoint : IVotesEndpoint
{
    private readonly TvMazeHttpClient _httpClient;

    public VotesEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<ShowVote>> GetShowVotesAsync(bool embedShow = false) =>
        await _httpClient.GetAsync<IEnumerable<ShowVote>>("v1/user/votes/shows".AppendEmbed(embedShow, "show")) ?? [];

    public Task<ShowVote?> GetShowVoteAsync(int showId)
    {
        Guard.Id(showId, nameof(showId));
        return _httpClient.GetAsync<ShowVote>($"v1/user/votes/shows/{showId}");
    }

    public Task<ShowVote?> VoteForShowAsync(int showId, int vote)
    {
        Guard.Id(showId, nameof(showId));
        Guard.Vote(vote);
        return _httpClient.SendForObjectAsync<ShowVote>(HttpMethod.Put, $"v1/user/votes/shows/{showId}", new VoteRequest(vote));
    }

    public Task<bool> RemoveShowVoteAsync(int showId)
    {
        Guard.Id(showId, nameof(showId));
        return _httpClient.SendForSuccessAsync(HttpMethod.Delete, $"v1/user/votes/shows/{showId}");
    }

    public async Task<IEnumerable<EpisodeVote>> GetEpisodeVotesAsync() =>
        await _httpClient.GetAsync<IEnumerable<EpisodeVote>>("v1/user/votes/episodes") ?? [];

    public Task<EpisodeVote?> GetEpisodeVoteAsync(int episodeId)
    {
        Guard.Id(episodeId, nameof(episodeId));
        return _httpClient.GetAsync<EpisodeVote>($"v1/user/votes/episodes/{episodeId}");
    }

    public Task<EpisodeVote?> VoteForEpisodeAsync(int episodeId, int vote)
    {
        Guard.Id(episodeId, nameof(episodeId));
        Guard.Vote(vote);
        return _httpClient.SendForObjectAsync<EpisodeVote>(HttpMethod.Put, $"v1/user/votes/episodes/{episodeId}", new VoteRequest(vote));
    }

    public Task<bool> RemoveEpisodeVoteAsync(int episodeId)
    {
        Guard.Id(episodeId, nameof(episodeId));
        return _httpClient.SendForSuccessAsync(HttpMethod.Delete, $"v1/user/votes/episodes/{episodeId}");
    }
}
