using System;
using System.Collections.Generic;
using System.Linq;

namespace TvMaze.Api.Client.Extensions;

internal static class UrlExtensions
{
    /// <summary>
    /// Appends name=value to the query string of a relative URL, escaping the value.
    /// </summary>
    public static string AppendQueryParam(this string url, string name, object value)
    {
        return url.AppendQueryParams(name, [Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty]);
    }

    /// <summary>
    /// Appends name=value once per value (e.g. embed[]=cast&amp;embed[]=episodes), escaping the values.
    /// </summary>
    public static string AppendQueryParams(this string url, string name, IEnumerable<string> values)
    {
        var pairs = values.Select(value => $"{name}={Uri.EscapeDataString(value)}").ToList();
        if (pairs.Count == 0)
        {
            return url;
        }

        var separator = url.Contains("?") ? "&" : "?";
        return url + separator + string.Join("&", pairs);
    }
}
