namespace TvMaze.Api.Client.Models;

/// <summary>
/// A person who worked on a single episode, with their crew type (e.g. "Story", "Director").
/// </summary>
public class GuestCrew
{
    public string? GuestCrewType { get; set; }

    public Person? Person { get; set; }
}
