using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models.User;

/// <summary>
/// One episode to mark in a bulk scrobble by episode ID.
/// </summary>
public class EpisodeScrobble
{
    /// <param name="episodeId">The TVmaze episode ID.</param>
    /// <param name="type">How to mark the episode.</param>
    /// <param name="markedAt">When the user watched the episode; null to let TVmaze decide.</param>
    public EpisodeScrobble(int episodeId, MarkType type, DateTimeOffset? markedAt = null)
    {
        EpisodeId = episodeId;
        Type = type;
        MarkedAt = markedAt;
    }

    public int EpisodeId { get; }

    public MarkType Type { get; }

    public DateTimeOffset? MarkedAt { get; }
}

/// <summary>
/// One episode of a show to mark in a bulk scrobble, identified by season and episode number or by air date.
/// </summary>
public class ShowEpisodeScrobble
{
    private ShowEpisodeScrobble(int? season, int? episode, DateTime? airDate, MarkType type, DateTimeOffset? markedAt)
    {
        Season = season;
        Episode = episode;
        AirDate = airDate;
        Type = type;
        MarkedAt = markedAt;
    }

    public int? Season { get; }

    public int? Episode { get; }

    public DateTime? AirDate { get; }

    public MarkType Type { get; }

    public DateTimeOffset? MarkedAt { get; }

    public static ShowEpisodeScrobble ByNumber(int season, int episode, MarkType type, DateTimeOffset? markedAt = null) =>
        new(season, episode, null, type, markedAt);

    public static ShowEpisodeScrobble ByAirDate(DateTime airDate, MarkType type, DateTimeOffset? markedAt = null) =>
        new(null, null, airDate.Date, type, markedAt);
}

/// <summary>
/// Identifies the show of a bulk scrobble by its TVmaze, TheTVDB or IMDb ID.
/// </summary>
public class ShowReference
{
    private ShowReference(string parameterName, string value)
    {
        ParameterName = parameterName;
        Value = value;
    }

    internal string ParameterName { get; }

    internal string Value { get; }

    public static ShowReference TvMaze(int showId) => new("tvmaze_id", showId.ToString(CultureInfo.InvariantCulture));

    public static ShowReference TheTvdb(int theTvdbId) => new("thetvdb_id", theTvdbId.ToString(CultureInfo.InvariantCulture));

    /// <param name="imdbId">The IMDb ID, sent as given (e.g. "tt0944947").</param>
    public static ShowReference Imdb(string imdbId) =>
        new("imdb_id", string.IsNullOrWhiteSpace(imdbId) ? throw new ArgumentNullException(nameof(imdbId)) : imdbId);

    public override string ToString() => $"{ParameterName}={Value}";
}

/// <summary>
/// The result for one item of a bulk scrobble, in the same order as the input.
/// </summary>
public class BulkResponseItem
{
    /// <summary>
    /// The HTTP status code for this item, e.g. 200 when it was marked or 404/422 when it failed.
    /// </summary>
    public int Code { get; set; }

    /// <summary>
    /// A human-readable error message, when the item failed.
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// The validation errors, when the item failed validation.
    /// </summary>
    public JsonElement? Errors { get; set; }

    /// <summary>
    /// The input that belonged to this item, when it failed.
    /// </summary>
    public JsonElement? Input { get; set; }

    /// <summary>
    /// The created or updated object, when the item succeeded.
    /// </summary>
    public JsonElement? Result { get; set; }

    public bool IsSuccess => Code >= 200 && Code < 300;
}
