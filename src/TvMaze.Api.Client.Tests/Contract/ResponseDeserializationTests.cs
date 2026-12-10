using TvMaze.Api.Client.Models;
using TvMaze.Api.Client.Tests.Fakes;
using Xunit;

namespace TvMaze.Api.Client.Tests.Contract;

/// <summary>
/// Contract tests: raw JSON shaped like real TVmaze responses goes through the real
/// HttpClient + System.Text.Json stack. Unlike tests that serialize a fixture with the same
/// serializer that reads it back, these fail when a dependency upgrade changes how JSON is
/// mapped (property names, _links/_embedded, string enums, dates, nulls, dictionaries).
/// </summary>
public class ResponseDeserializationTests
{
    private const string ShowJson =
        """
        {
          "id": 1,
          "url": "https://www.tvmaze.com/shows/1/under-the-dome",
          "name": "Under the Dome",
          "type": "Scripted",
          "language": "English",
          "genres": ["Drama", "Science-Fiction", "Thriller"],
          "status": "Ended",
          "runtime": 60,
          "averageRuntime": 61,
          "premiered": "2013-06-24",
          "ended": "2015-09-10",
          "officialSite": "http://www.cbs.com/shows/under-the-dome/",
          "schedule": { "time": "22:00", "days": ["Thursday"] },
          "rating": { "average": 6.5 },
          "weight": 98,
          "network": {
            "id": 2,
            "name": "CBS",
            "country": { "name": "United States", "code": "US", "timezone": "America/New_York" },
            "officialSite": "https://www.cbs.com/"
          },
          "webChannel": null,
          "dvdCountry": null,
          "externals": { "tvrage": 25988, "thetvdb": 264492, "imdb": "tt1553656" },
          "image": {
            "medium": "https://static.tvmaze.com/uploads/images/medium_portrait/81/202627.jpg",
            "original": "https://static.tvmaze.com/uploads/images/original_untouched/81/202627.jpg"
          },
          "summary": "<p><b>Under the Dome</b> is the story of a small town...</p>",
          "updated": 1704794065,
          "_links": {
            "self": { "href": "https://api.tvmaze.com/shows/1" },
            "previousepisode": { "href": "https://api.tvmaze.com/episodes/185054", "name": "The Enemy Within" }
          },
          "_embedded": {
            "episodes": [
              {
                "id": 1,
                "url": "https://www.tvmaze.com/episodes/1/under-the-dome-1x01-pilot",
                "name": "Pilot",
                "season": 1,
                "number": 1,
                "type": "regular",
                "airdate": "2013-06-24",
                "airtime": "22:00",
                "airstamp": "2013-06-25T02:00:00+00:00",
                "runtime": 60,
                "rating": { "average": 6.8 },
                "image": null,
                "summary": null,
                "_links": { "self": { "href": "https://api.tvmaze.com/episodes/1" } }
              }
            ],
            "previousepisode": {
              "id": 185054,
              "name": "The Enemy Within",
              "season": 3,
              "number": 13,
              "type": "regular",
              "airdate": "2015-09-10",
              "airtime": "22:00",
              "airstamp": "2015-09-11T02:00:00+00:00",
              "rating": { "average": null }
            },
            "cast": [
              {
                "person": {
                  "id": 1,
                  "url": "https://www.tvmaze.com/people/1/mike-vogel",
                  "name": "Mike Vogel",
                  "country": { "name": "United States", "code": "US", "timezone": "America/New_York" },
                  "birthday": "1979-07-17",
                  "deathday": null,
                  "gender": "Male",
                  "image": null,
                  "_links": { "self": { "href": "https://api.tvmaze.com/people/1" } }
                },
                "character": {
                  "id": 1,
                  "url": "https://www.tvmaze.com/characters/1/under-the-dome-dale-barbie-barbara",
                  "name": "Dale \"Barbie\" Barbara",
                  "image": null
                },
                "self": false,
                "voice": true
              }
            ]
          }
        }
        """;

    private readonly FakeHttpMessageHandler _handler = new();
    private readonly ITvMazeClient _tvMazeClient;

    public ResponseDeserializationTests()
    {
        _tvMazeClient = new TvMazeClient(new HttpClient(_handler));
    }

    [Fact]
    public async Task Show_FullPayload_MapsEveryField()
    {
        _handler.RespondWith(ShowJson);

        var show = await _tvMazeClient.Shows.GetShowMainInformationAsync(
            1, ShowEmbeddingFlags.Episodes | ShowEmbeddingFlags.PreviousEpisode | ShowEmbeddingFlags.Cast);

        Assert.NotNull(show);
        Assert.Equal(1, show.Id);
        Assert.Equal("Under the Dome", show.Name);
        Assert.Equal(["Drama", "Science-Fiction", "Thriller"], show.Genres!);
        Assert.Equal(60, show.Runtime);
        Assert.Equal(61, show.AverageRuntime);
        Assert.Equal(new DateTime(2013, 6, 24), show.Premiered);
        Assert.Equal(new DateTime(2015, 9, 10), show.Ended);
        Assert.Equal("22:00", show.Schedule!.Time);
        Assert.Equal(["Thursday"], show.Schedule.Days);
        Assert.Equal(6.5, show.Rating!.Average);
        Assert.Equal(98, show.Weight);
        Assert.Equal("CBS", show.Network!.Name);
        Assert.Equal("US", show.Network.Country!.Code);
        Assert.Equal("America/New_York", show.Network.Country.Timezone);
        Assert.Null(show.WebChannel);
        Assert.Equal(25988, show.Externals!.TvRage);
        Assert.Equal(264492, show.Externals.TheTvdb);
        Assert.Equal("tt1553656", show.Externals.Imdb);
        Assert.EndsWith("202627.jpg", show.Image!.Original);
        Assert.Equal(1704794065, show.Updated);

        // "_links" with lower-case "previousepisode"
        Assert.Equal("https://api.tvmaze.com/shows/1", show.Links!.Self!.Href);
        Assert.NotNull(show.Links.PreviousEpisode);

        // "_embedded"
        var embedded = show.Embedded!;
        var episode = Assert.Single(embedded.Episodes);
        Assert.Equal("Pilot", episode.Name);
        Assert.Equal(EpisodeType.Regular, episode.Type);
        Assert.Equal("2013-06-24", episode.AirDate);
        Assert.Equal("22:00", episode.AirTime);
        Assert.Equal(new DateTimeOffset(2013, 6, 25, 2, 0, 0, TimeSpan.Zero), episode.AirStamp);
        Assert.Null(episode.Image);
        Assert.Null(episode.Summary);

        Assert.Equal(185054, embedded.PreviousEpisode!.Id);
        Assert.Null(embedded.PreviousEpisode.Rating!.Average);
        Assert.Null(embedded.NextEpisode);

        var cast = Assert.Single(embedded.Cast);
        Assert.Equal("Mike Vogel", cast.Person!.Name);
        Assert.Equal(new Uri("https://www.tvmaze.com/people/1/mike-vogel"), cast.Person.Url);
        Assert.Equal(new DateTime(1979, 7, 17), cast.Person.Birthday);
        Assert.Null(cast.Person.Deathday);
        Assert.Equal("Dale \"Barbie\" Barbara", cast.Character!.Name);
        Assert.False(cast.Self);
        Assert.True(cast.Voice);

        // Embeddings that weren't in the payload keep their empty defaults.
        Assert.Empty(embedded.Crew);
        Assert.Empty(embedded.Seasons);
    }

    [Theory]
    [InlineData("regular", EpisodeType.Regular)]
    [InlineData("significant_special", EpisodeType.SignificantSpecial)]
    [InlineData("insignificant_special", EpisodeType.InsignificantSpecial)]
    public async Task Episode_TypeString_MapsToEnum(string jsonType, EpisodeType expected)
    {
        _handler.RespondWith($$"""{ "id": 1, "season": 1, "number": null, "type": "{{jsonType}}" }""");

        var episode = await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(1);

        Assert.NotNull(episode);
        Assert.Equal(expected, episode.Type);
        Assert.Null(episode.Number);
    }

    [Fact]
    public async Task Episode_EmbeddedShow_IsMapped()
    {
        _handler.RespondWith(
            """
            {
              "id": 1, "season": 1, "number": 1, "type": "regular",
              "airstamp": "2013-06-24T22:00:00-04:00",
              "_embedded": { "show": { "id": 1, "name": "Under the Dome" } }
            }
            """);

        var episode = await _tvMazeClient.Episodes.GetEpisodeMainInformationAsync(1, EpisodeEmbeddingFlags.Show);

        Assert.NotNull(episode);
        Assert.Equal(TimeSpan.FromHours(-4), episode.AirStamp!.Value.Offset);
        Assert.Equal("Under the Dome", episode.Embedded!.Show!.Name);
    }

    [Fact]
    public async Task Seasons_AreMapped()
    {
        _handler.RespondWith(
            """
            [
              {
                "id": 1, "url": "https://www.tvmaze.com/seasons/1/under-the-dome-season-1",
                "number": 1, "name": "", "episodeOrder": 13,
                "premiereDate": "2013-06-24", "endDate": "2013-09-16",
                "network": { "id": 2, "name": "CBS" }, "webChannel": null,
                "image": null, "summary": "",
                "_links": { "self": { "href": "https://api.tvmaze.com/seasons/1" } }
              }
            ]
            """);

        var seasons = await _tvMazeClient.Shows.GetShowSeasonsAsync(1);

        var season = Assert.Single(seasons);
        Assert.Equal(13, season.EpisodeOrder);
        Assert.Equal("2013-06-24", season.PremiereDate);
        Assert.Equal(new DateTime(2013, 9, 16), season.EndDate);
        Assert.Equal("CBS", season.Network!.Name);
    }

    [Fact]
    public async Task Crew_IsMapped()
    {
        _handler.RespondWith("""[ { "type": "Creator", "person": { "id": 3, "name": "Brian K. Vaughan" } } ]""");

        var crew = Assert.Single(await _tvMazeClient.Shows.GetShowCrewAsync(1));

        Assert.Equal("Creator", crew.Type);
        Assert.Equal("Brian K. Vaughan", crew.Person!.Name);
    }

    [Fact]
    public async Task Images_TypeStringAndResolutions_AreMapped()
    {
        _handler.RespondWith(
            """
            [
              {
                "id": 7, "type": "poster", "main": true,
                "resolutions": {
                  "original": { "url": "https://static.tvmaze.com/original.jpg", "width": 680, "height": 1000 },
                  "medium": { "url": "https://static.tvmaze.com/medium.jpg", "width": 210, "height": 295 }
                }
              },
              { "id": 8, "type": "background", "main": false, "resolutions": { "original": { "url": "x" } } },
              { "id": 9, "type": null, "main": false, "resolutions": { "original": { "url": "y" } } }
            ]
            """);

        var images = (await _tvMazeClient.Shows.GetShowImagesAsync(1)).ToList();

        Assert.Equal(3, images.Count);
        Assert.Equal(ShowImageType.Poster, images[0].Type);
        Assert.True(images[0].Main);
        Assert.Equal(680, images[0].Resolutions!.Original!.Width);
        Assert.Equal(295, images[0].Resolutions!.Medium!.Height);
        Assert.Equal(ShowImageType.Background, images[1].Type);
        Assert.Null(images[1].Resolutions!.Medium);
        Assert.Null(images[2].Type);
    }

    [Fact]
    public async Task Akas_NullCountry_IsMapped()
    {
        _handler.RespondWith(
            """
            [
              { "name": "Под куполом", "country": { "name": "Russian Federation", "code": "RU", "timezone": "Asia/Kamchatka" } },
              { "name": "Die Kuppel", "country": null }
            ]
            """);

        var akas = (await _tvMazeClient.Shows.GetShowAkasAsync(1)).ToList();

        Assert.Equal("Под куполом", akas[0].Name);
        Assert.Equal("RU", akas[0].Country!.Code);
        Assert.Null(akas[1].Country);
    }

    [Fact]
    public async Task ShowSearch_ScoreAndShow_AreMapped()
    {
        _handler.RespondWith("""[ { "score": 0.9077, "show": { "id": 139, "name": "Girls" } } ]""");

        var result = Assert.Single(await _tvMazeClient.Search.ShowSearchAsync("girls"));

        Assert.Equal(0.9077, result.Score);
        Assert.Equal(139, result.Show!.Id);
    }

    [Fact]
    public async Task ShowUpdates_DictionaryWithIntKeys_IsMapped()
    {
        _handler.RespondWith("""{ "1": 1704794065, "2": 1704067200 }""");

        var updates = (await _tvMazeClient.Updates.GetShowUpdatesAsync()).OrderBy(x => x.Id).ToList();

        Assert.Equal(2, updates.Count);
        Assert.Equal(1, updates[0].Id);
        Assert.Equal(1704794065d, updates[0].Timestamp);
        Assert.Equal(2, updates[1].Id);
    }

    [Fact]
    public async Task UnknownProperties_AreIgnored()
    {
        _handler.RespondWith("""{ "id": 5, "name": "x", "someNewField": { "nested": [1, 2] }, "_links": { "self": { "href": "h" }, "other": {} } }""");

        var show = await _tvMazeClient.Shows.GetShowMainInformationAsync(5);

        Assert.NotNull(show);
        Assert.Equal(5, show.Id);
    }
}
