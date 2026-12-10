using System;

namespace TvMaze.Api.Client.Models;

[Flags]
public enum PersonEmbeddingFlags
{
    None = 0,
    CastCredits = 1,
    CrewCredits = 2,
    GuestCastCredits = 4
}
