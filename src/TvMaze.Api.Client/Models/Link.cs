namespace TvMaze.Api.Client.Models;

/// <summary>
/// A HAL link to a related resource, e.g. the show or character of a cast credit.
/// </summary>
public class Link
{
    public string? Href { get; set; }

    public string? Name { get; set; }
}
