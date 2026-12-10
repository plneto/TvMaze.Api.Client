using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models.User;

public class MarkedEpisode
{
    [JsonPropertyName("episode_id")]
    public int EpisodeId { get; set; }

    /// <summary>
    /// When the user watched the episode, as Unix time in seconds; 0 if unknown.
    /// </summary>
    [JsonPropertyName("marked_at")]
    public long MarkedAt { get; set; }

    [JsonConverter(typeof(JsonNumberEnumConverter<MarkType>))]
    public MarkType Type { get; set; }

    [JsonPropertyName("_embedded")]
    public MarkedEpisodeEmbeddings? Embedded { get; set; }
}

public class MarkedEpisodeEmbeddings
{
    public Episode? Episode { get; set; }
}
