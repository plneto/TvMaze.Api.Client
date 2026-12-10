using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using TvMaze.Api.Client.Extensions;
using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Endpoints.Schedule;

public class ScheduleEndpoint : IScheduleEndpoint
{
    private readonly TvMazeHttpClient _httpClient;

    public ScheduleEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Episode>> GetScheduleAsync(string? countryCode = null, DateTime? date = null)
    {
        var url = "schedule";
        if (!string.IsNullOrEmpty(countryCode))
        {
            url = url.AppendQueryParam("country", countryCode!);
        }

        url = AppendDate(url, date);

        var response = await _httpClient.GetAsync<IEnumerable<Episode>>(url);
        return response ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Episode>> GetWebScheduleAsync(DateTime? date = null, string? countryCode = null)
    {
        var url = AppendDate("schedule/web", date);

        // An empty country is meaningful here: it selects global web channels only.
        if (countryCode != null)
        {
            url = url.AppendQueryParam("country", countryCode);
        }

        var response = await _httpClient.GetAsync<IEnumerable<Episode>>(url);
        return response ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Episode>> GetFullScheduleAsync()
    {
        var response = await _httpClient.GetAsync<IEnumerable<Episode>>("schedule/full");
        return response ?? [];
    }

    private static string AppendDate(string url, DateTime? date) =>
        date.HasValue
            ? url.AppendQueryParam("date", date.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
            : url;
}
