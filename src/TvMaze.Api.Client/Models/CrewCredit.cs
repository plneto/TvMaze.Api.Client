using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

/// <summary>
/// A show the person is in the main crew of, with their crew type (e.g. "Creator"). The show is
/// referenced in <see cref="Links"/>, and included in <see cref="Embedded"/> when requested.
/// </summary>
public class CrewCredit
{
    public string? Type { get; set; }

    [JsonPropertyName("_links")]
    public Links? Links { get; set; }

    [JsonPropertyName("_embedded")]
    public CrewCreditEmbeddings? Embedded { get; set; }
}

public class CrewCreditEmbeddings
{
    public Show? Show { get; set; }
}
