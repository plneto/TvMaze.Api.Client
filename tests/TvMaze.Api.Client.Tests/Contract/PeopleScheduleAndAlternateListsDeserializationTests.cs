using TvMaze.Api.Client.Models;
using TvMaze.Api.Client.Tests.Fakes;
using Xunit;

namespace TvMaze.Api.Client.Tests.Contract;

/// <summary>
/// Contract tests for the people, credits, guest cast/crew, schedule, alternate list and updates
/// endpoints, using JSON trimmed from real TVmaze responses.
/// </summary>
public class PeopleScheduleAndAlternateListsDeserializationTests
{
    private const string PersonJson =
        """
        {
          "id": 1, "url": "https://www.tvmaze.com/people/1/mike-vogel", "name": "Mike Vogel",
          "country": { "name": "United States", "code": "US", "timezone": "America/New_York" },
          "birthday": "1979-07-17", "deathday": null, "gender": "Male",
          "image": { "medium": "https://static.tvmaze.com/m.jpg", "original": "https://static.tvmaze.com/o.jpg" },
          "updated": 1726491029,
          "_links": { "self": { "href": "https://api.tvmaze.com/people/1" } }
        }
        """;

    private readonly FakeHttpMessageHandler _handler = new();
    private readonly ITvMazeClient _tvMazeClient;

    public PeopleScheduleAndAlternateListsDeserializationTests()
    {
        _tvMazeClient = new TvMazeClient(new HttpClient(_handler));
    }

    [Fact]
    public async Task PeopleSearch_ScoreAndPerson_AreMapped()
    {
        _handler.RespondWith($$"""[ { "score": 0.71, "person": {{PersonJson}} } ]""");

        var result = Assert.Single(await _tvMazeClient.Search.PeopleSearchAsync("mike vogel"));

        Assert.Equal(0.71, result.Score);
        Assert.Equal("Mike Vogel", result.Person!.Name);
        Assert.Equal(1726491029, result.Person.Updated);
    }

    [Fact]
    public async Task Person_WithEmbeddedCredits_IsMapped()
    {
        _handler.RespondWith(
            """
            {
              "id": 1, "name": "Mike Vogel",
              "_embedded": {
                "castcredits": [ { "self": false, "voice": false, "_links": {
                  "show": { "href": "https://api.tvmaze.com/shows/1", "name": "Under the Dome" },
                  "character": { "href": "https://api.tvmaze.com/characters/1", "name": "Dale \"Barbie\" Barbara" } } } ],
                "crewcredits": [ { "type": "Producer", "_links": { "show": { "href": "https://api.tvmaze.com/shows/2", "name": "X" } } } ],
                "guestcastcredits": [ { "self": true, "voice": false, "_links": {
                  "episode": { "href": "https://api.tvmaze.com/episodes/13205", "name": "First You Dream, Then You Die" },
                  "character": { "href": "https://api.tvmaze.com/characters/50333", "name": "Deputy Zack Shelby" } } } ]
              }
            }
            """);

        var person = await _tvMazeClient.People.GetPersonMainInformationAsync(
            1, PersonEmbeddingFlags.CastCredits | PersonEmbeddingFlags.CrewCredits | PersonEmbeddingFlags.GuestCastCredits);

        Assert.NotNull(person);
        var castCredit = Assert.Single(person.Embedded!.CastCredits);
        Assert.Equal("Under the Dome", castCredit.Links!.Show!.Name);
        Assert.Equal("https://api.tvmaze.com/characters/1", castCredit.Links.Character!.Href);
        Assert.Equal("Producer", Assert.Single(person.Embedded.CrewCredits).Type);
        var guestCredit = Assert.Single(person.Embedded.GuestCastCredits);
        Assert.True(guestCredit.Self);
        Assert.Equal("First You Dream, Then You Die", guestCredit.Links!.Episode!.Name);
    }

    [Fact]
    public async Task CastCredits_WithEmbeddedShowAndCharacter_AreMapped()
    {
        _handler.RespondWith(
            """
            [ {
              "self": false, "voice": true,
              "_links": { "show": { "href": "https://api.tvmaze.com/shows/1", "name": "Under the Dome" } },
              "_embedded": {
                "show": { "id": 1, "name": "Under the Dome", "premiered": "2013-06-24" },
                "character": { "id": 1, "url": "https://www.tvmaze.com/characters/1/x", "name": "Dale \"Barbie\" Barbara", "image": null }
              }
            } ]
            """);

        var credit = Assert.Single(await _tvMazeClient.People.GetPersonCastCreditsAsync(
            1, CastCreditEmbeddingFlags.Show | CastCreditEmbeddingFlags.Character));

        Assert.True(credit.Voice);
        Assert.Equal(new DateTime(2013, 6, 24), credit.Embedded!.Show!.Premiered);
        Assert.Equal("Dale \"Barbie\" Barbara", credit.Embedded.Character!.Name);
    }

    [Fact]
    public async Task CrewCredits_WithEmbeddedShow_AreMapped()
    {
        _handler.RespondWith(
            """[ { "type": "Co-Executive Producer", "_links": { "show": { "href": "https://api.tvmaze.com/shows/7" } }, "_embedded": { "show": { "id": 7, "name": "Homeland" } } } ]""");

        var credit = Assert.Single(await _tvMazeClient.People.GetPersonCrewCreditsAsync(100, embedShow: true));

        Assert.Equal("Co-Executive Producer", credit.Type);
        Assert.Equal("Homeland", credit.Embedded!.Show!.Name);
    }

    [Fact]
    public async Task GuestCastCredits_WithEmbeddedEpisode_AreMapped()
    {
        _handler.RespondWith(
            """[ { "self": false, "voice": false, "_embedded": { "episode": { "id": 13205, "name": "First You Dream, Then You Die", "season": 1, "number": 1, "type": "regular" } } } ]""");

        var credit = Assert.Single(await _tvMazeClient.People.GetPersonGuestCastCreditsAsync(1, GuestCastCreditEmbeddingFlags.Episode));

        Assert.Equal(13205, credit.Embedded!.Episode!.Id);
        Assert.Equal(EpisodeType.Regular, credit.Embedded.Episode.Type);
    }

    [Fact]
    public async Task GuestCastAndCrew_AreMapped()
    {
        _handler
            .RespondWith($$"""[ { "person": {{PersonJson}}, "character": { "id": 9, "name": "Norrie" }, "self": false, "voice": false } ]""")
            .RespondWith($$"""[ { "person": {{PersonJson}}, "guestCrewType": "Story" } ]""");

        var cast = Assert.Single(await _tvMazeClient.Episodes.GetEpisodeGuestCastAsync(1));
        var crew = Assert.Single(await _tvMazeClient.Episodes.GetEpisodeGuestCrewAsync(1));

        Assert.Equal("Norrie", cast.Character!.Name);
        Assert.Equal("Mike Vogel", cast.Person!.Name);
        Assert.Equal("Story", crew.GuestCrewType);
        Assert.Equal("US", crew.Person!.Country!.Code);
    }

    [Fact]
    public async Task SeasonEpisodes_WithEmbeddedGuestCastAndCrew_AreMapped()
    {
        _handler.RespondWith(
            $$"""
            [ { "id": 1, "season": 1, "number": 1, "type": "regular", "_embedded": {
                "guestcast": [ { "person": {{PersonJson}}, "character": { "id": 9, "name": "Norrie" }, "self": false, "voice": false } ],
                "guestcrew": [ { "person": {{PersonJson}}, "guestCrewType": "Director" } ] } } ]
            """);

        var episode = Assert.Single(await _tvMazeClient.Shows.GetSeasonEpisodesAsync(
            1, EpisodeEmbeddingFlags.GuestCast | EpisodeEmbeddingFlags.GuestCrew));

        Assert.Equal("Norrie", Assert.Single(episode.Embedded!.GuestCast).Character!.Name);
        Assert.Equal("Director", Assert.Single(episode.Embedded.GuestCrew).GuestCrewType);
    }

    [Fact]
    public async Task Schedule_ShowProperty_IsMapped()
    {
        _handler.RespondWith(
            """[ { "id": 3000001, "name": "Episode 1", "season": 2024, "number": 1, "type": "regular", "airdate": "2024-12-02", "airtime": "06:00", "airstamp": "2024-12-02T06:00:00+00:00", "show": { "id": 1820, "name": "Breakfast", "network": { "id": 12, "name": "BBC One" } } } ]""");

        var episode = Assert.Single(await _tvMazeClient.Schedule.GetScheduleAsync("GB", new DateTime(2024, 12, 2)));

        Assert.Equal("Breakfast", episode.Show!.Name);
        Assert.Equal("BBC One", episode.Show.Network!.Name);
    }

    [Fact]
    public async Task WebSchedule_EmbeddedShow_IsMapped()
    {
        _handler.RespondWith(
            """[ { "id": 3000002, "season": 1, "number": 3, "type": "regular", "_embedded": { "show": { "id": 77, "name": "Streamed", "webChannel": { "id": 1, "name": "Netflix", "country": null } } } } ]""");

        var episode = Assert.Single(await _tvMazeClient.Schedule.GetWebScheduleAsync(new DateTime(2024, 12, 2), ""));

        Assert.Null(episode.Show);
        Assert.Equal("Netflix", episode.Embedded!.Show!.WebChannel!.Name);
        Assert.Null(episode.Embedded.Show.WebChannel.Country);
    }

    [Fact]
    public async Task AlternateList_WithEmbeddedAlternateEpisodes_IsMapped()
    {
        _handler.RespondWith(
            """
            {
              "id": 1, "url": "https://www.tvmaze.com/alternatelists/1/firefly-dvd-release",
              "dvd_release": true, "verbatim_order": false, "country_premiere": false, "streaming_premiere": false,
              "broadcast_premiere": false, "language_premiere": true, "language": "English",
              "network": null, "webChannel": null,
              "_links": { "self": { "href": "https://api.tvmaze.com/alternatelists/1" } },
              "_embedded": { "alternateepisodes": [
                { "id": 46, "name": "Serenity", "season": 1, "number": 1, "type": "regular",
                  "airdate": "", "airtime": "", "airstamp": null, "runtime": 86,
                  "_links": { "episodes": [ { "href": "https://api.tvmaze.com/episodes/13005" } ] } } ] }
            }
            """);

        var list = await _tvMazeClient.Shows.GetAlternateListAsync(1, embedAlternateEpisodes: true);

        Assert.NotNull(list);
        Assert.True(list.DvdRelease);
        Assert.False(list.VerbatimOrder);
        Assert.True(list.LanguagePremiere);
        Assert.Equal("English", list.Language);
        var episode = Assert.Single(list.Embedded!.AlternateEpisodes);
        Assert.Equal("Serenity", episode.Name);
        Assert.Equal("", episode.AirDate);
        Assert.Null(episode.AirStamp);
        Assert.Equal(86, episode.Runtime);
        Assert.Equal("https://api.tvmaze.com/episodes/13005", Assert.Single(episode.Links!.Episodes!).Href);
    }

    [Fact]
    public async Task AlternateEpisodes_WithEmbeddedEpisodes_AreMapped()
    {
        _handler.RespondWith(
            """[ { "id": 46, "name": "Serenity", "season": 1, "number": null, "type": "significant_special", "_embedded": { "episodes": [ { "id": 13005, "name": "Serenity", "season": 1, "number": 11, "type": "regular" } ] } } ]""");

        var episode = Assert.Single(await _tvMazeClient.Shows.GetAlternateEpisodesAsync(1, embedEpisodes: true));

        Assert.Null(episode.Number);
        Assert.Equal(EpisodeType.SignificantSpecial, episode.Type);
        Assert.Equal(11, Assert.Single(episode.Embedded!.Episodes).Number);
    }

    [Fact]
    public async Task PersonUpdates_AreMapped()
    {
        _handler.RespondWith("""{ "276": 1796900092, "546": 1796824270 }""");

        var updates = (await _tvMazeClient.Updates.GetPersonUpdatesAsync(UpdatesSince.Day)).OrderBy(u => u.Id).ToList();

        Assert.Equal([276, 546], updates.Select(u => u.Id));
        Assert.Equal(1796900092d, updates[0].Timestamp);
    }

    [Fact]
    public async Task PeopleIndex_PastTheEnd_ReturnsEmpty()
    {
        _handler.RespondWith("""{"name":"Not Found","message":"","code":0,"status":404}""", 404);

        Assert.Empty(await _tvMazeClient.People.GetPeopleAsync(100000));
    }
}
