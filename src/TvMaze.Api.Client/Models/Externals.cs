using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

public class Externals
{
    [JsonPropertyName("tvrage")]
    public int? TvRage { get; set; }
        
    [JsonPropertyName("thetvdb")]
    public int? TheTvdb { get; set; }
        
    public string? Imdb { get; set; }
}