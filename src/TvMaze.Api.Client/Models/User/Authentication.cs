using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models.User;

/// <summary>
/// A started authentication request. Poll with <see cref="Token"/> until the user confirms it.
/// </summary>
public class AuthenticationRequest
{
    public string? Token { get; set; }

    /// <summary>
    /// Where the user can confirm the request, if they are logged in to TVmaze on this device.
    /// </summary>
    [JsonPropertyName("confirm_url")]
    public string? ConfirmUrl { get; set; }
}

public enum AuthenticationPollStatus
{
    /// <summary>The user confirmed the request; the API key is in the result.</summary>
    Confirmed,

    /// <summary>The user has not confirmed the request yet; poll again later (at most every 10 seconds).</summary>
    Pending,

    /// <summary>The request does not exist, or its API key was already returned by an earlier poll.</summary>
    NotFound
}

public class AuthenticationPollResult
{
    public AuthenticationPollStatus Status { get; set; }

    /// <summary>The user's API key, when <see cref="Status"/> is <see cref="AuthenticationPollStatus.Confirmed"/>.</summary>
    public string? ApiKey { get; set; }

    /// <summary>The user's username, when <see cref="Status"/> is <see cref="AuthenticationPollStatus.Confirmed"/>.</summary>
    public string? Username { get; set; }
}

public enum PremiumLevel
{
    None = 0,
    Bronze = 1,
    Silver = 2,
    Gold = 3
}
