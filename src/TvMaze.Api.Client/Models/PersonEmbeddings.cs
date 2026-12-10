using System.Collections.Generic;

namespace TvMaze.Api.Client.Models;

public class PersonEmbeddings
{
    public IEnumerable<CastCredit> CastCredits { get; set; } = [];

    public IEnumerable<CrewCredit> CrewCredits { get; set; } = [];

    public IEnumerable<GuestCastCredit> GuestCastCredits { get; set; } = [];
}
