namespace TvMaze.Api.Client.Models;

/// <summary>
/// Limits the updates lists to items updated within the given period.
/// </summary>
public enum UpdatesSince
{
    /// <summary>Every item, with the time it was last updated.</summary>
    All = 0,
    Day,
    Week,
    Month
}
