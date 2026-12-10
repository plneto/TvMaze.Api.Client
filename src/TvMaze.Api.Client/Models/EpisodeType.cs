using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models;

public enum EpisodeType
{
    Regular,
    [JsonStringEnumMemberName("significant_special")]
    SignificantSpecial,
    [JsonStringEnumMemberName("insignificant_special")]
    InsignificantSpecial
}