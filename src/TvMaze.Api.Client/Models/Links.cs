using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

public class Links
{
    public Self? Self { get; set; }

    [JsonPropertyName("previousepisode")]
    public PreviousEpisode? PreviousEpisode { get; set; }

    [JsonPropertyName("nextepisode")]
    public NextEpisode? NextEpisode { get; set; }

    public Link? Show { get; set; }

    public Link? Character { get; set; }

    public Link? Episode { get; set; }

    /// <summary>
    /// The regular episodes an alternate episode corresponds to.
    /// </summary>
    public List<Link>? Episodes { get; set; }
}