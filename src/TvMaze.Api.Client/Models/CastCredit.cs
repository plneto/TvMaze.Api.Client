using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

/// <summary>
/// A show the person is in the main cast of, as a character. The show and character are
/// referenced in <see cref="Links"/>, and included in <see cref="Embedded"/> when requested.
/// </summary>
public class CastCredit
{
    public bool Self { get; set; }

    public bool Voice { get; set; }

    [JsonPropertyName("_links")]
    public Links? Links { get; set; }

    [JsonPropertyName("_embedded")]
    public CastCreditEmbeddings? Embedded { get; set; }
}

public class CastCreditEmbeddings
{
    public Show? Show { get; set; }

    public Character? Character { get; set; }
}

[System.Flags]
public enum CastCreditEmbeddingFlags
{
    None = 0,
    Show = 1,
    Character = 2
}
