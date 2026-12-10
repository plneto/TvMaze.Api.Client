using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

/// <summary>
/// An alternate ordering of a show's episodes, e.g. the DVD release order.
/// </summary>
public class AlternateList
{
    public int Id { get; set; }

    public string? Url { get; set; }

    [JsonPropertyName("dvd_release")]
    public bool DvdRelease { get; set; }

    [JsonPropertyName("verbatim_order")]
    public bool VerbatimOrder { get; set; }

    [JsonPropertyName("country_premiere")]
    public bool CountryPremiere { get; set; }

    [JsonPropertyName("streaming_premiere")]
    public bool StreamingPremiere { get; set; }

    [JsonPropertyName("broadcast_premiere")]
    public bool BroadcastPremiere { get; set; }

    [JsonPropertyName("language_premiere")]
    public bool LanguagePremiere { get; set; }

    public string? Language { get; set; }

    public Network? Network { get; set; }

    public WebChannel? WebChannel { get; set; }

    [JsonPropertyName("_links")]
    public Links? Links { get; set; }

    [JsonPropertyName("_embedded")]
    public AlternateListEmbeddings? Embedded { get; set; }
}

public class AlternateListEmbeddings
{
    public IEnumerable<AlternateEpisode> AlternateEpisodes { get; set; } = [];
}
