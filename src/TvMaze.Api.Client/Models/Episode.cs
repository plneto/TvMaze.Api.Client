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

    /// <summary>
    /// The episode's show. Only set by the country schedule (<c>/schedule</c>); other endpoints
    /// embed the show in <see cref="Embedded"/> instead.
    /// </summary>
    public Show? Show { get; set; }

    [JsonPropertyName("_links")]
    public Links? Links { get; set; }

    [JsonPropertyName("_embedded")]
    public EpisodeEmbeddings? Embedded { get; set; }
}