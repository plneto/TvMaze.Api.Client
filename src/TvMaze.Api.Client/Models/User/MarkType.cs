namespace TvMaze.Api.Client.Models.User;

/// <summary>
/// How an episode is marked. Sent to and from TVmaze as a number.
/// </summary>
public enum MarkType
{
    Watched = 0,
    Acquired = 1,
    Skipped = 2
}
