using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

public class Links
{
    public Self? Self { get; set; }

    [JsonPropertyName("previousepisode")]
    public PreviousEpisode? PreviousEpisode { get; set; }

    [JsonPropertyName("nextepisode")]
    public NextEpisode? NextEpisode { get; set; }
}