using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Endpoints.People;

public interface IPeopleEndpoint
{
    /// <summary>
    /// Retrieve all primary information for a given person.
    ///
    /// https://www.tvmaze.com/api#person-main-information
    /// </summary>
    /// <param name="personId">The person ID</param>
    /// <param name="embeddings">Additional information to include in the response.</param>
    /// <returns>Returns the person, or null if there is no person with this ID.</returns>
    Task<Person?> GetPersonMainInformationAsync(int personId, PersonEmbeddingFlags embeddings = PersonEmbeddingFlags.None);

    /// <summary>
    /// Retrieve all (show-level) cast credits for a person: a show and the character played in it.
    ///
    /// https://www.tvmaze.com/api#person-cast-credits
    /// </summary>
    /// <param name="personId">The person ID</param>
    /// <param name="embeddings">Include the full show and/or character instead of only links to them.</param>
    /// <returns>Returns the cast credits, or an empty list if there is no person with this ID.</returns>
    Task<IEnumerable<CastCredit>> GetPersonCastCreditsAsync(int personId, CastCreditEmbeddingFlags embeddings = CastCreditEmbeddingFlags.None);

    /// <summary>
    /// Retrieve all (show-level) crew credits for a person: a show and the person's crew type in it.
    ///
    /// https://www.tvmaze.com/api#person-crew-credits
    /// </summary>
    /// <param name="personId">The person ID</param>
    /// <param name="embedShow">Include the full show instead of only a link to it.</param>
    /// <returns>Returns the crew credits, or an empty list if there is no person with this ID.</returns>
    Task<IEnumerable<CrewCredit>> GetPersonCrewCreditsAsync(int personId, bool embedShow = false);

    /// <summary>
    /// Retrieve all (episode-level) guest cast credits for a person: an episode and the character played in it.
    ///
    /// https://www.tvmaze.com/api#person-guest-cast-credits
    /// </summary>
    /// <param name="personId">The person ID</param>
    /// <param name="embeddings">Include the full episode and/or character instead of only links to them.</param>
    /// <returns>Returns the guest cast credits, or an empty list if there is no person with this ID.</returns>
    Task<IEnumerable<GuestCastCredit>> GetPersonGuestCastCreditsAsync(int personId, GuestCastCreditEmbeddingFlags embeddings = GuestCastCreditEmbeddingFlags.None);

    /// <summary>
    /// A list of all people in the TVmaze database, paginated by person ID, at most 1000 per page.
    /// Page 0 starts at ID 0. Some pages may hold fewer than 1000 people (e.g. deleted people).
    ///
    /// https://www.tvmaze.com/api#people-index
    /// </summary>
    /// <param name="page">The page number, from 0.</param>
    /// <returns>Returns the people on the page, or an empty list past the last page.</returns>
    Task<IEnumerable<Person>> GetPeopleAsync(int page);
}
