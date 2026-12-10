using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Endpoints.Updates;

public interface IUpdatesEndpoint
{
    /// <summary>
    /// A list of all shows in the TVmaze database and the timestamp when they were last updated.
    /// Changes to a show's episodes or images also count as an update of the show.
    ///
    /// https://www.tvmaze.com/api#show-updates
    /// </summary>
    /// <param name="since">Only include shows updated in the last day, week or month.</param>
    /// <returns>Returns a list of shows and the timestamp (Unix time) when they were last updated</returns>
    Task<IEnumerable<ShowLastUpdated>> GetShowUpdatesAsync(UpdatesSince since = UpdatesSince.All);

    /// <summary>
    /// A list of all people in the TVmaze database and the timestamp when they were last updated.
    /// Adding or removing a cast or crew credit also counts as an update of the person.
    ///
    /// https://www.tvmaze.com/api#person-updates
    /// </summary>
    /// <param name="since">Only include people updated in the last day, week or month.</param>
    /// <returns>Returns a list of people and the timestamp (Unix time) when they were last updated</returns>
    Task<IEnumerable<PersonLastUpdated>> GetPersonUpdatesAsync(UpdatesSince since = UpdatesSince.All);
}
