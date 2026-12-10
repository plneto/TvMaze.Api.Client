using System;
using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

public class Character
{
    public int Id { get; set; }

    public Uri? Url { get; set; }

    public string? Name { get; set; }

    public Image? Image { get; set; }

    [JsonPropertyName("_links")]
    public Links? Links { get; set; }
}