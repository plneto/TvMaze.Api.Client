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

