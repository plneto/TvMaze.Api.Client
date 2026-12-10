using System.Net.Http;
using TvMaze.Api.Client.Configuration;
using TvMaze.Api.Client.Endpoints.Episodes;
using TvMaze.Api.Client.Endpoints.Lookup;
using TvMaze.Api.Client.Endpoints.People;
using TvMaze.Api.Client.Endpoints.Schedule;
using TvMaze.Api.Client.Endpoints.Search;
using TvMaze.Api.Client.Endpoints.Shows;
using TvMaze.Api.Client.Endpoints.Updates;

namespace TvMaze.Api.Client;

public class TvMazeClient : ITvMazeClient
{
    public TvMazeClient()
        : this(new HttpClient(), null)
    {
    }

    public TvMazeClient(HttpClient httpClient)
        : this(httpClient, null)
    {
    }

    public TvMazeClient(HttpClient httpClient, IRateLimitingStrategy? rateLimitingStrategy)
    {
        if (rateLimitingStrategy == null)
        {
            rateLimitingStrategy = new ThrowExceptionRateLimitingStrategy();
        }

        // Requests go to httpClient.BaseAddress if the caller set one, otherwise to the TVmaze API.
        var tvMazeHttpClient = new TvMazeHttpClient(httpClient, rateLimitingStrategy);

        Search = new SearchEndpoint(tvMazeHttpClient);
        Shows = new ShowsEndpoint(tvMazeHttpClient);
        Episodes = new EpisodesEndpoint(tvMazeHttpClient);
        Updates = new UpdatesEndpoint(tvMazeHttpClient);
        Lookup = new LookupEndpoint(tvMazeHttpClient);
        Schedule = new ScheduleEndpoint(tvMazeHttpClient);
        People = new PeopleEndpoint(tvMazeHttpClient);
    }

    public ISearchEndpoint Search { get; }

    public IShowsEndpoint Shows { get; }

    public IEpisodesEndpoint Episodes { get; }

    public IUpdatesEndpoint Updates { get; }

    public ILookupEndpoint Lookup { get; }

    public IScheduleEndpoint Schedule { get; }

    public IPeopleEndpoint People { get; }
}