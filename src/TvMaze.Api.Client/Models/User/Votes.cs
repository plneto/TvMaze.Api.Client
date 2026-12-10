using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models.User;

public class ShowVote
{
    [JsonPropertyName("show_id")]
    public int ShowId { get; set; }

    /// <summary>
    /// When the user voted, as Unix time in seconds.
    /// </summary>
    [JsonPropertyName("voted_at")]
    public long VotedAt { get; set; }

    /// <summary>
    /// The vote, from 1 to 10.
    /// </summary>
    public int Vote { get; set; }

    [JsonPropertyName("_embedded")]
    public ShowFollowEmbeddings? Embedded { get; set; }
}

public class EpisodeVote
{
    [JsonPropertyName("episode_id")]
    public int EpisodeId { get; set; }

    /// <summary>
    /// When the user voted, as Unix time in seconds.
    /// </summary>
    [JsonPropertyName("voted_at")]
    public long VotedAt { get; set; }

    /// <summary>
    /// The vote, from 1 to 10.
    /// </summary>
    public int Vote { get; set; }
}
