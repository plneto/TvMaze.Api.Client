using System;
using System.Globalization;
using System.Text.Json.Serialization;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

// Request bodies of the user API, in its snake_case format. Optional values are left out
// instead of being sent as null.

internal sealed class MarkRequest
{
    public MarkRequest(MarkType type, DateTimeOffset? markedAt)
    {
        Type = type;
        MarkedAt = markedAt?.ToUnixTimeSeconds();
    }

    [JsonPropertyName("marked_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? MarkedAt { get; }

    [JsonPropertyName("type")]
    [JsonConverter(typeof(JsonNumberEnumConverter<MarkType>))]
    public MarkType Type { get; }
}

internal sealed class EpisodeScrobbleRequest
{
    public EpisodeScrobbleRequest(EpisodeScrobble scrobble)
    {
        EpisodeId = scrobble.EpisodeId;
        MarkedAt = scrobble.MarkedAt?.ToUnixTimeSeconds();
        Type = scrobble.Type;
    }

    [JsonPropertyName("episode_id")]
    public int EpisodeId { get; }

    [JsonPropertyName("marked_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? MarkedAt { get; }

    [JsonPropertyName("type")]
    [JsonConverter(typeof(JsonNumberEnumConverter<MarkType>))]
    public MarkType Type { get; }
}

internal sealed class ShowEpisodeScrobbleRequest
{
    public ShowEpisodeScrobbleRequest(ShowEpisodeScrobble scrobble)
    {
        Season = scrobble.Season;
        Episode = scrobble.Episode;
        AirDate = scrobble.AirDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        MarkedAt = scrobble.MarkedAt?.ToUnixTimeSeconds();
        Type = scrobble.Type;
    }

    [JsonPropertyName("season")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Season { get; }

    [JsonPropertyName("episode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Episode { get; }

    [JsonPropertyName("airdate")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AirDate { get; }

    [JsonPropertyName("marked_at")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public long? MarkedAt { get; }

    [JsonPropertyName("type")]
    [JsonConverter(typeof(JsonNumberEnumConverter<MarkType>))]
    public MarkType Type { get; }
}

internal sealed class TagRequest
{
    public TagRequest(string name) => Name = name;

    [JsonPropertyName("name")]
    public string Name { get; }
}

internal sealed class VoteRequest
{
    public VoteRequest(int vote) => Vote = vote;

    [JsonPropertyName("vote")]
    public int Vote { get; }
}

internal sealed class AuthStartRequest
{
    public AuthStartRequest(string email, bool emailConfirmation)
    {
        Email = email;
        EmailConfirmation = emailConfirmation;
    }

    [JsonPropertyName("email")]
    public string Email { get; }

    [JsonPropertyName("email_confirmation")]
    public bool EmailConfirmation { get; }
}

internal sealed class AuthPollRequest
{
    public AuthPollRequest(string token) => Token = token;

    [JsonPropertyName("token")]
    public string Token { get; }
}

internal sealed class ValidateResponse
{
    public PremiumLevel Premium { get; set; }
}

internal static class Guard
{
    public static void Id(int id, string name)
    {
        if (id <= 0)
        {
            throw new ArgumentException(name);
        }
    }

    public static void Vote(int vote)
    {
        if (vote is < 1 or > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(vote), vote, "A vote must be from 1 to 10.");
        }
    }
}
