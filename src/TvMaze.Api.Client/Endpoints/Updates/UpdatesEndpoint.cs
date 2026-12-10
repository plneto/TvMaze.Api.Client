using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TvMaze.Api.Client.Extensions;
using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Endpoints.Updates;

public class UpdatesEndpoint : IUpdatesEndpoint
{
    private readonly TvMazeHttpClient _httpClient;

    public UpdatesEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<ShowLastUpdated>> GetShowUpdatesAsync(UpdatesSince since = UpdatesSince.All)
    {
        var response = await GetUpdatesAsync("updates/shows", since);
        return response.Select(x => new ShowLastUpdated { Id = x.Key, Timestamp = x.Value });
    }

    /// <inheritdoc />
    public async Task<IEnumerable<PersonLastUpdated>> GetPersonUpdatesAsync(UpdatesSince since = UpdatesSince.All)
    {
        var response = await GetUpdatesAsync("updates/people", since);
        return response.Select(x => new PersonLastUpdated { Id = x.Key, Timestamp = x.Value });
    }

    private async Task<Dictionary<int, double>> GetUpdatesAsync(string url, UpdatesSince since)
    {
        var sinceValue = since switch
        {
            UpdatesSince.All => null,
            UpdatesSince.Day => "day",
            UpdatesSince.Week => "week",
            UpdatesSince.Month => "month",
            _ => throw new ArgumentOutOfRangeException(nameof(since), since, null),
        };

        if (sinceValue != null)
        {
            url = url.AppendQueryParam("since", sinceValue);
        }

        return await _httpClient.GetAsync<Dictionary<int, double>>(url) ?? [];
    }
}
