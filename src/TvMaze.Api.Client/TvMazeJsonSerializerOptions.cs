using System.Text.Json;
using System.Text.Json.Serialization;

namespace TvMaze.Api.Client;

internal static class TvMazeJsonSerializerOptions
{
    /// <summary>
    /// camelCase, case-insensitive property names, and enums read from their names
    /// (or [JsonStringEnumMemberName]) as well as from numbers.
    /// </summary>
    public static readonly JsonSerializerOptions Default = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };
}
