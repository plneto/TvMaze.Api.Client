using TvMaze.Api.Client.Models;

namespace TvMaze.Api.Client.Tests.TestData;

/// <summary>
/// Fully populated models for round-trip tests. Every property has a non-default value so a
/// property that stops being serialized or read shows up as a difference.
/// </summary>
internal static class SampleModels
{
    public static Episode Episode() => new()
    {
        Id = 4952,
        Type = EpisodeType.SignificantSpecial,
        Url = "https://www.tvmaze.com/episodes/4952/game-of-thrones-1x01-winter-is-coming",
        Name = "Winter is Coming",
        Season = 1,
        Number = 1,
        AirDate = "2011-04-17",
        AirTime = "21:00",
        AirStamp = new DateTimeOffset(2011, 4, 18, 1, 0, 0, TimeSpan.Zero),
        Runtime = 60,
        Image = Image(),
        Summary = "<p>Lord Eddard Stark is torn between his family and an old friend.</p>",
        Rating = new Rating { Average = 8.1 },
        Links = new Links { Self = new Self { Href = "https://api.tvmaze.com/episodes/4952" } },
    };

    public static Show Show() => new()
    {
        Id = 82,
        Url = "https://www.tvmaze.com/shows/82/game-of-thrones",
        Name = "Game of Thrones",
        Type = "Scripted",
        Language = "English",
        Genres = ["Drama", "Adventure", "Fantasy"],
        Status = "Ended",
        Runtime = 60,
        AverageRuntime = 61,
        Premiered = new DateTime(2011, 4, 17),
        Ended = new DateTime(2019, 5, 19),
        OfficialSite = "http://www.hbo.com/game-of-thrones",
        Schedule = new Schedule { Time = "21:00", Days = ["Sunday"] },
        Rating = new Rating { Average = 8.9 },
        Weight = 99,
        Network = new Network
        {
            Id = 8,
            Name = "HBO",
            Country = new Country { Name = "United States", Code = "US", Timezone = "America/New_York" },
            OfficialSite = "https://www.hbo.com/",
        },
        WebChannel = new WebChannel { Id = 329, Name = "HBO Max", OfficialSite = "https://www.max.com/" },
        Externals = new Externals { TvRage = 24493, TheTvdb = 121361, Imdb = "tt0944947" },
        Image = Image(),
        Summary = "<p>Based on the bestselling book series <i>A Song of Ice and Fire</i>.</p>",
        Updated = 1704794122,
        Links = new Links
        {
            Self = new Self { Href = "https://api.tvmaze.com/shows/82" },
            PreviousEpisode = new PreviousEpisode { Href = "https://api.tvmaze.com/episodes/1623968" },
        },
    };

    private static Image Image() => new()
    {
        Medium = "https://static.tvmaze.com/uploads/images/medium_portrait/498/1245274.jpg",
        Original = "https://static.tvmaze.com/uploads/images/original_untouched/498/1245274.jpg",
    };
}
