using System.Collections.Generic;
using System.Linq;
using TvMaze.Api.Client.Extensions;

namespace TvMaze.Api.Client.Models;

public class ShowEmbeddings
{
    private static readonly IReadOnlyDictionary<ShowEmbeddingFlags, string> EmbeddingValueMapping =
        new Dictionary<ShowEmbeddingFlags, string>
        {
            {ShowEmbeddingFlags.Cast, "cast"},
            { ShowEmbeddingFlags.Crew, "crew" },
            {ShowEmbeddingFlags.Episodes, "episodes"},
            {ShowEmbeddingFlags.PreviousEpisode, "previousepisode"},
            { ShowEmbeddingFlags.NextEpisode, "nextepisode" },
            { ShowEmbeddingFlags.Seasons, "seasons" },
            { ShowEmbeddingFlags.Images, "images" },
        };

    public static string AddQueryStringToUrl(string url, ShowEmbeddingFlags embeddingFlags)
    {
        if (embeddingFlags == ShowEmbeddingFlags.None)
        {
            return url;
        }

        return url.AppendQueryParams(TvMazeQueryParameters.EmbedArray, embeddingFlags
            .GetSelectedFlags(ShowEmbeddingFlags.None)
            .Select(flag => EmbeddingValueMapping[flag]));
    }

    public IEnumerable<Episode> Episodes { get; set; } = [];

    public IEnumerable<Cast> Cast { get; set; } = [];

    public IEnumerable<Crew> Crew { get; set; } = [];

    public IEnumerable<Season> Seasons { get; set; } = [];

    public IEnumerable<ShowImage> Images { get; set; } = [];

    public Episode? PreviousEpisode { get; set; }

    public Episode? NextEpisode { get; set; }
}