using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

/// <summary>
/// An episode's position in an <see cref="AlternateList"/>. The regular episodes it corresponds
/// to are referenced in <see cref="Links"/>, and included in <see cref="Embedded"/> when requested.
/// </summary>
public class AlternateEpisode
{
    public int Id { get; set; }

    public string? Url { get; set; }

    public string? Name { get; set; }

    public int Season { get; set; }

    public int? Number { get; set; }

    public EpisodeType Type { get; set; }

    [JsonPropertyName("airdate")]
    public string? AirDate { get; set; }

    [JsonPropertyName("airtime")]
    public string? AirTime { get; set; }

    [JsonPropertyName("airstamp")]
    public DateTimeOffset? AirStamp { get; set; }

    public int? Runtime { get; set; }

    [JsonPropertyName("_links")]
    public Links? Links { get; set; }

    [JsonPropertyName("_embedded")]
    public AlternateEpisodeEmbeddings? Embedded { get; set; }
}

public class AlternateEpisodeEmbeddings
{
    public IEnumerable<Episode> Episodes { get; set; } = [];
}
