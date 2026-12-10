using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Endpoints.Schedule;

public interface IScheduleEndpoint
{
    /// <summary>
    /// The episodes airing on a day in a country, in the order they air. Only episodes airing on a
    /// network or a local web channel are included; global web channels (e.g. Netflix) are in the web schedule.
    /// Each episode's show is in <see cref="Episode.Show"/>.
    ///
    /// https://www.tvmaze.com/api#schedule
    /// </summary>
    /// <param name="countryCode">An ISO 3166-1 country code (use "GB", not "UK"). Defaults to "US".</param>
    /// <param name="date">The day. Defaults to today.</param>
    /// <returns>Returns the list of episodes.</returns>
    Task<IEnumerable<Episode>> GetScheduleAsync(string? countryCode = null, DateTime? date = null);

    /// <summary>
    /// The episodes released on a day on web/streaming channels. Each episode's show is in
    /// <see cref="EpisodeEmbeddings.Show"/>.
    ///
    /// https://www.tvmaze.com/api#web-schedule
    /// </summary>
    /// <param name="date">The day. Defaults to today.</param>
    /// <param name="countryCode">
    /// null for both local and global web channels; an ISO 3166-1 country code for that country's local web channels;
    /// an empty string for global web channels only.
    /// </param>
    /// <returns>Returns the list of episodes.</returns>
    Task<IEnumerable<Episode>> GetWebScheduleAsync(DateTime? date = null, string? countryCode = null);

    /// <summary>
    /// The full schedule is a list of all future episodes known to TVmaze, regardless of their country.
    /// Be advised that this endpoint's response is at least several MB large. As opposed to the other endpoints, results are cached for 24 hours.
    ///
    /// https://www.tvmaze.com/api#full-schedule
    /// </summary>
    /// <returns>Returns list of episodes</returns>
    Task<IEnumerable<Episode>> GetFullScheduleAsync();
}
