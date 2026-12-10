using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Extensions;
using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Endpoints.People;

public class PeopleEndpoint : IPeopleEndpoint
{
    private static readonly IReadOnlyDictionary<PersonEmbeddingFlags, string> PersonEmbeds =
        new Dictionary<PersonEmbeddingFlags, string>
        {
            { PersonEmbeddingFlags.CastCredits, "castcredits" },
            { PersonEmbeddingFlags.CrewCredits, "crewcredits" },
            { PersonEmbeddingFlags.GuestCastCredits, "guestcastcredits" },
        };

    private static readonly IReadOnlyDictionary<CastCreditEmbeddingFlags, string> CastCreditEmbeds =
        new Dictionary<CastCreditEmbeddingFlags, string>
        {
            { CastCreditEmbeddingFlags.Show, "show" },
            { CastCreditEmbeddingFlags.Character, "character" },
        };

    private static readonly IReadOnlyDictionary<GuestCastCreditEmbeddingFlags, string> GuestCastCreditEmbeds =
        new Dictionary<GuestCastCreditEmbeddingFlags, string>
        {
            { GuestCastCreditEmbeddingFlags.Episode, "episode" },
            { GuestCastCreditEmbeddingFlags.Character, "character" },
        };

    private readonly TvMazeHttpClient _httpClient;

    public PeopleEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public Task<Person?> GetPersonMainInformationAsync(int personId, PersonEmbeddingFlags embeddings = PersonEmbeddingFlags.None)
    {
        ValidateId(personId);

        return _httpClient.GetAsync<Person>($"people/{personId}".AppendEmbeds(embeddings, PersonEmbeds));
    }

    /// <inheritdoc />
    public async Task<IEnumerable<CastCredit>> GetPersonCastCreditsAsync(int personId, CastCreditEmbeddingFlags embeddings = CastCreditEmbeddingFlags.None)
    {
        ValidateId(personId);

        var response = await _httpClient.GetAsync<IEnumerable<CastCredit>>(
            $"people/{personId}/castcredits".AppendEmbeds(embeddings, CastCreditEmbeds));
        return response ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<CrewCredit>> GetPersonCrewCreditsAsync(int personId, bool embedShow = false)
    {
        ValidateId(personId);

        var response = await _httpClient.GetAsync<IEnumerable<CrewCredit>>(
            $"people/{personId}/crewcredits".AppendEmbed(embedShow, "show"));
        return response ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<GuestCastCredit>> GetPersonGuestCastCreditsAsync(int personId, GuestCastCreditEmbeddingFlags embeddings = GuestCastCreditEmbeddingFlags.None)
    {
        ValidateId(personId);

        var response = await _httpClient.GetAsync<IEnumerable<GuestCastCredit>>(
            $"people/{personId}/guestcastcredits".AppendEmbeds(embeddings, GuestCastCreditEmbeds));
        return response ?? [];
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Person>> GetPeopleAsync(int page)
    {
        if (page < 0)
        {
            throw new ArgumentException(nameof(page));
        }

        var response = await _httpClient.GetAsync<IEnumerable<Person>>("people".AppendQueryParam(TvMazeQueryParameters.Page, page));
        return response ?? [];
    }

    private static void ValidateId(int personId)
    {
        if (personId <= 0)
        {
            throw new ArgumentException(nameof(personId));
        }
    }
}
