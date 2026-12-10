using System;
using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

public class Episode
{
    public int Id { get; set; }

    public EpisodeType Type { get; set; }

    public string? Url { get; set; }

    public string? Name { get; set; }

    public int Season { get; set; }

    public int? Number { get; set; }

    [JsonPropertyName("airdate")]
    public string? AirDate { get; set; }

    [JsonPropertyName("airtime")]
    public string? AirTime { get; set; }

    [JsonPropertyName("airstamp")]
    public DateTimeOffset? AirStamp { get; set; }

    public int? Runtime { get; set; }

    public Image? Image { get; set; }

    public string? Summary { get; set; }

    public Rating? Rating { get; set; }

    [JsonPropertyName("_links")]
    public Links? Links { get; set; }

    [JsonPropertyName("_embedded")]
    public EpisodeEmbeddings? Embedded { get; set; }
}