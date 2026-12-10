using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models.User;

public class Tag
{
    public int Id { get; set; }

    public string? Name { get; set; }
}

/// <summary>
/// A show the user tagged with a tag.
/// </summary>
public class TagInstance
{
    [JsonPropertyName("show_id")]
    public int ShowId { get; set; }

    [JsonPropertyName("_embedded")]
    public ShowFollowEmbeddings? Embedded { get; set; }
}
