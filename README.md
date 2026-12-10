# TVmaze API Client (.NET/C#) [![Build status](https://github.com/plneto/TvMaze.Api.Client/actions/workflows/nuget.yml/badge.svg?branch=master)](https://github.com/plneto/TvMaze.Api.Client/actions/workflows/nuget.yml) [![NuGet Version](http://img.shields.io/nuget/v/TvMaze.Api.Client.svg?style=flat)](https://www.nuget.org/packages/TvMaze.Api.Client/) [![NuGet Downloads](https://img.shields.io/nuget/dt/TvMaze.Api.Client.svg)](https://www.nuget.org/packages/TvMaze.Api.Client/)

A client written in .NET/C# for the TVmaze API - https://www.tvmaze.com/api

## Usage:

```c#
var client = new TvMazeClient();

// Search for shows
var searchResult = await client.Search.ShowSearchAsync("query");

// Get show main information
var showInformation = await client.Shows.GetShowMainInformationAsync(showId);

// Get a person with their cast credits
var person = await client.People.GetPersonMainInformationAsync(personId, PersonEmbeddingFlags.CastCredits);
```

## Endpoints Implemented:

All endpoints of the public [TVmaze API](https://www.tvmaze.com/api) are implemented.

### Search (`client.Search`, `client.Lookup`)
| Endpoint              | Method                                        |
| --------------------- | --------------------------------------------- |
| Show Search           | `ShowSearchAsync`                             |
| Show Single Search    | `ShowSingleSearchAsync`                       |
| Show Lookup           | `GetShowByTvRageIdAsync`, `GetShowByTheTvdbIdAsync`, `GetShowByImdbIdAsync` |
| People Search         | `PeopleSearchAsync`                           |

### Schedule (`client.Schedule`)
| Endpoint             | Method                  |
| -------------------- | ----------------------- |
| Schedule             | `GetScheduleAsync`      |
| Web/Stream Schedule  | `GetWebScheduleAsync`   |
| Full Schedule        | `GetFullScheduleAsync`  |

### Shows (`client.Shows`)
| Endpoint              | Method                                  |
| --------------------- | --------------------------------------- |
| Show Main Information | `GetShowMainInformationAsync`           |
| Show Episode List     | `GetShowEpisodeListAsync`               |
| Show Alternate Lists  | `GetShowAlternateListsAsync`            |
| Alternate List        | `GetAlternateListAsync`                 |
| Alternate Episodes    | `GetAlternateEpisodesAsync`             |
| Episode By Number     | `GetEpisodeByNumberAsync`               |
| Episodes By Date      | `GetEpisodesByDateAsync`                |
| Show Seasons          | `GetShowSeasonsAsync`                   |
| Season Episodes       | `GetSeasonEpisodesAsync`                |
| Show Cast             | `GetShowCastAsync`                      |
| Show Crew             | `GetShowCrewAsync`                      |
| Show AKA's            | `GetShowAkasAsync`                      |
| Show Images           | `GetShowImagesAsync`                    |
| Show Index            | `GetShowsAsync`                         |

### Episodes (`client.Episodes`)
| Endpoint                 | Method                            |
| ------------------------ | --------------------------------- |
| Episode Main Information | `GetEpisodeMainInformationAsync`  |
| Episode Guest Cast       | `GetEpisodeGuestCastAsync`        |
| Episode Guest Crew       | `GetEpisodeGuestCrewAsync`        |

### People (`client.People`)
| Endpoint                  | Method                             |
| ------------------------- | ---------------------------------- |
| Person Main Information   | `GetPersonMainInformationAsync`    |
| Person Cast Credits       | `GetPersonCastCreditsAsync`        |
| Person Crew Credits       | `GetPersonCrewCreditsAsync`        |
| Person Guest Cast Credits | `GetPersonGuestCastCreditsAsync`   |
| Person Index              | `GetPeopleAsync`                   |

### Updates (`client.Updates`)
| Endpoint       | Method                   |
| -------------- | ------------------------ |
| Show Updates   | `GetShowUpdatesAsync`    |
| Person Updates | `GetPersonUpdatesAsync`  |

## User API (premium)

TVmaze's [user API](https://static.tvmaze.com/apidoc/) works on behalf of one user: marked episodes, followed shows, people, networks and web channels, tags, votes and scrobbling. It needs the user's TVmaze username and API key, from their [dashboard](https://www.tvmaze.com/dashboard). Most endpoints require a [premium](https://www.tvmaze.com/premium) account; scrobbling works for every user.

```c#
var user = new TvMazeUserClient("username", "api key");

// null if the credentials are invalid, otherwise None/Bronze/Silver/Gold
var premium = await user.ValidateCredentialsAsync();

await user.Follows.FollowShowAsync(82);
var followed = await user.Follows.GetFollowedShowsAsync(embedShow: true);

await user.MarkedEpisodes.MarkEpisodeAsync(4952, MarkType.Watched, DateTimeOffset.Now);
await user.Votes.VoteForShowAsync(82, 9);

// Mark several episodes at once; each item reports its own result
var results = await user.Scrobble.ScrobbleShowEpisodesAsync(
    ShowReference.TvMaze(82),
    [ShowEpisodeScrobble.ByNumber(1, 1, MarkType.Watched), ShowEpisodeScrobble.ByNumber(1, 2, MarkType.Watched)]);
```

"Get" methods return `null` when the item isn't marked, followed or voted for. "Remove", "Unfollow" and "Delete" methods return `false` when there was nothing to remove. Invalid credentials (401) and invalid input (422) throw an `UnexpectedResponseStatusException` with TVmaze's error message.

To get a user's API key without asking for their password, use `TvMazeAuthClient`. TVmaze emails the user a confirmation link:

```c#
var auth = new TvMazeAuthClient();
var request = await auth.StartAuthenticationAsync("user@example.com");

// Polls every 10 seconds until the user confirms; cancel the token to give up
var confirmed = await auth.WaitForConfirmationAsync(request.Token!, cancellationToken: timeout.Token);
var user = new TvMazeUserClient(confirmed.Username!, confirmed.ApiKey!);
```

The credentials are added to each request, not to the `HttpClient`, so one `HttpClient` can be shared by `TvMazeClient` and several `TvMazeUserClient` instances.
