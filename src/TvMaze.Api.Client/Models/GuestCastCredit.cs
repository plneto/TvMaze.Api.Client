using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

/// <summary>
/// An episode the person guest starred in, as a character. The episode and character are
/// referenced in <see cref="Links"/>, and included in <see cref="Embedded"/> when requested.
/// </summary>
public class GuestCastCredit
{
    public bool Self { get; set; }

    public bool Voice { get; set; }

    [JsonPropertyName("_links")]
    public Links? Links { get; set; }

    [JsonPropertyName("_embedded")]
    public GuestCastCreditEmbeddings? Embedded { get; set; }
}

public class GuestCastCreditEmbeddings
{
    public Episode? Episode { get; set; }

    public Character? Character { get; set; }
}

[System.Flags]
public enum GuestCastCreditEmbeddingFlags
{
    None = 0,
    Episode = 1,
    Character = 2
}
