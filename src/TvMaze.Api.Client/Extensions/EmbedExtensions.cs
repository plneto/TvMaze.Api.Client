using System;
using System.Collections.Generic;
using System.Linq;

namespace TvMaze.Api.Client.Extensions;

internal static class EmbedExtensions
{
    /// <summary>
    /// Appends embed[]=name for every flag set in <paramref name="flags"/>.
    /// </summary>
    public static string AppendEmbeds<TFlags>(this string url, TFlags flags, IReadOnlyDictionary<TFlags, string> names)
        where TFlags : struct, Enum
    {
        return url.AppendQueryParams(
            TvMazeQueryParameters.EmbedArray,
            flags.GetSelectedFlags(default).Select(flag => names[flag]));
    }

    /// <summary>
    /// Appends embed=name when <paramref name="embed"/> is true.
    /// </summary>
    public static string AppendEmbed(this string url, bool embed, string name)
    {
        return embed ? url.AppendQueryParam(TvMazeQueryParameters.Embed, name) : url;
    }
}
