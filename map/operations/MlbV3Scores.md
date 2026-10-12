<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Scores — operations

Accessor: `client.MlbV3Scores` · Source: `src/SportsDataIo/Api/MlbV3Scores.cs` · 26 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresAreGamesInProgress(MlbV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `bool`
- **Error**: `ApiException<MlbV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresAreGamesInProgressRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresAreGamesInProgressRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `MlbV3ScoresAreGamesInProgressError` | `src/SportsDataIo/Errors/MlbV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresGamesBasicByDateFinal(MlbV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasic2>`
- **Error**: `ApiException<MlbV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresGamesBasicByDateFinalRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresGamesBasicByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasic2` | `src/SportsDataIo/Models/ScoreBasic2.cs` |
| `MlbV3ScoresGamesBasicByDateFinalError` | `src/SportsDataIo/Errors/MlbV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresGamesBasicByDateLiveFinal(MlbV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasic2>`
- **Error**: `ApiException<MlbV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresGamesBasicByDateLiveFinalRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresGamesBasicByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasic2` | `src/SportsDataIo/Models/ScoreBasic2.cs` |
| `MlbV3ScoresGamesBasicByDateLiveFinalError` | `src/SportsDataIo/Errors/MlbV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresGamesByDateFinal(MlbV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Game6>`
- **Error**: `ApiException<MlbV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game6` | `src/SportsDataIo/Models/Game6.cs` |
| `MlbV3ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/MlbV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresGamesByDateLiveFinal(MlbV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Game6>`
- **Error**: `ApiException<MlbV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game6` | `src/SportsDataIo/Models/Game6.cs` |
| `MlbV3ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/MlbV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresNews(MlbV3ScoresNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<News>`
- **Error**: `ApiException<MlbV3ScoresNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresNewsRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News` | `src/SportsDataIo/Models/News.cs` |
| `MlbV3ScoresNewsError` | `src/SportsDataIo/Errors/MlbV3ScoresNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresNewsByDate(MlbV3ScoresNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<News>`
- **Error**: `ApiException<MlbV3ScoresNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresNewsByDateRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News` | `src/SportsDataIo/Models/News.cs` |
| `MlbV3ScoresNewsByDateError` | `src/SportsDataIo/Errors/MlbV3ScoresNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresPlayerDetailsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresPlayerDetailsByActive(MlbV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Player2>`
- **Error**: `ApiException<MlbV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresPlayerDetailsByActiveRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresPlayerDetailsByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player2` | `src/SportsDataIo/Models/Player2.cs` |
| `MlbV3ScoresPlayerDetailsByActiveError` | `src/SportsDataIo/Errors/MlbV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresPlayerDetailsByFreeAgents

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresPlayerDetailsByFreeAgents(MlbV3ScoresPlayerDetailsByFreeAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Player2>`
- **Error**: `ApiException<MlbV3ScoresPlayerDetailsByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresPlayerDetailsByFreeAgentsRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresPlayerDetailsByFreeAgentsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player2` | `src/SportsDataIo/Models/Player2.cs` |
| `MlbV3ScoresPlayerDetailsByFreeAgentsError` | `src/SportsDataIo/Errors/MlbV3ScoresPlayerDetailsByFreeAgentsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresPlayerProfilesByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresPlayerProfilesByActive(MlbV3ScoresPlayerProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasic2>`
- **Error**: `ApiException<MlbV3ScoresPlayerProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresPlayerProfilesByActiveRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresPlayerProfilesByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic2` | `src/SportsDataIo/Models/PlayerBasic2.cs` |
| `MlbV3ScoresPlayerProfilesByActiveError` | `src/SportsDataIo/Errors/MlbV3ScoresPlayerProfilesByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresPlayerProfilesByFreeAgents

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresPlayerProfilesByFreeAgents(MlbV3ScoresPlayerProfilesByFreeAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasic2>`
- **Error**: `ApiException<MlbV3ScoresPlayerProfilesByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresPlayerProfilesByFreeAgentsRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresPlayerProfilesByFreeAgentsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic2` | `src/SportsDataIo/Models/PlayerBasic2.cs` |
| `MlbV3ScoresPlayerProfilesByFreeAgentsError` | `src/SportsDataIo/Errors/MlbV3ScoresPlayerProfilesByFreeAgentsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresPlayerProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresPlayerProfilesByTeam(MlbV3ScoresPlayerProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerBasic2>`
- **Error**: `ApiException<MlbV3ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresPlayerProfilesByTeamRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresPlayerProfilesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic2` | `src/SportsDataIo/Models/PlayerBasic2.cs` |
| `MlbV3ScoresPlayerProfilesByTeamError` | `src/SportsDataIo/Errors/MlbV3ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresPlayersDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresPlayersDetailsByTeam(MlbV3ScoresPlayersDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<Player2>`
- **Error**: `ApiException<MlbV3ScoresPlayersDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresPlayersDetailsByTeamRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresPlayersDetailsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player2` | `src/SportsDataIo/Models/Player2.cs` |
| `MlbV3ScoresPlayersDetailsByTeamError` | `src/SportsDataIo/Errors/MlbV3ScoresPlayersDetailsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresSchedules(MlbV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Game6>`
- **Error**: `ApiException<MlbV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresSchedulesRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game6` | `src/SportsDataIo/Models/Game6.cs` |
| `MlbV3ScoresSchedulesError` | `src/SportsDataIo/Errors/MlbV3ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresSchedulesBasic(MlbV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<ScheduleBasic2>`
- **Error**: `ApiException<MlbV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScheduleBasic2` | `src/SportsDataIo/Models/ScheduleBasic2.cs` |
| `MlbV3ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/MlbV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresSeasonCurrent(MlbV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Season1`
- **Error**: `ApiException<MlbV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresSeasonCurrentRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Season1` | `src/SportsDataIo/Models/Season1.cs` |
| `MlbV3ScoresSeasonCurrentError` | `src/SportsDataIo/Errors/MlbV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresStadiums(MlbV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Stadium3>`
- **Error**: `ApiException<MlbV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresStadiumsRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresStadiumsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Stadium3` | `src/SportsDataIo/Models/Stadium3.cs` |
| `MlbV3ScoresStadiumsError` | `src/SportsDataIo/Errors/MlbV3ScoresStadiumsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresStandings(MlbV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Standing2>`
- **Error**: `ApiException<MlbV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresStandingsRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresStandingsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Standing2` | `src/SportsDataIo/Models/Standing2.cs` |
| `MlbV3ScoresStandingsError` | `src/SportsDataIo/Errors/MlbV3ScoresStandingsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresTeamGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresTeamGameLogsBySeason(MlbV3ScoresTeamGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Teamid`, `Numberofgames`
- **Returns**: `IReadOnlyList<TeamGame2>`
- **Error**: `ApiException<MlbV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresTeamGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresTeamGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame2` | `src/SportsDataIo/Models/TeamGame2.cs` |
| `MlbV3ScoresTeamGameLogsBySeasonError` | `src/SportsDataIo/Errors/MlbV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresTeamGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresTeamGameStatsByDateFinal(MlbV3ScoresTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGame2>`
- **Error**: `ApiException<MlbV3ScoresTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresTeamGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresTeamGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame2` | `src/SportsDataIo/Models/TeamGame2.cs` |
| `MlbV3ScoresTeamGameStatsByDateFinalError` | `src/SportsDataIo/Errors/MlbV3ScoresTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresTeamGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresTeamGameStatsByDateLiveFinal(MlbV3ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGame2>`
- **Error**: `ApiException<MlbV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresTeamGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresTeamGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame2` | `src/SportsDataIo/Models/TeamGame2.cs` |
| `MlbV3ScoresTeamGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/MlbV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresTeamProfilesAll(MlbV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Team2>`
- **Error**: `ApiException<MlbV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresTeamProfilesAllRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresTeamProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Team2` | `src/SportsDataIo/Models/Team2.cs` |
| `MlbV3ScoresTeamProfilesAllError` | `src/SportsDataIo/Errors/MlbV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresTeamProfilesByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresTeamProfilesByActive(MlbV3ScoresTeamProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Team2>`
- **Error**: `ApiException<MlbV3ScoresTeamProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresTeamProfilesByActiveRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresTeamProfilesByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Team2` | `src/SportsDataIo/Models/Team2.cs` |
| `MlbV3ScoresTeamProfilesByActiveError` | `src/SportsDataIo/Errors/MlbV3ScoresTeamProfilesByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresTeamProfilesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresTeamProfilesBySeason(MlbV3ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Team2>`
- **Error**: `ApiException<MlbV3ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresTeamProfilesBySeasonRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresTeamProfilesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Team2` | `src/SportsDataIo/Models/Team2.cs` |
| `MlbV3ScoresTeamProfilesBySeasonError` | `src/SportsDataIo/Errors/MlbV3ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresTeamSeasonStats(MlbV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeason2>`
- **Error**: `ApiException<MlbV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresTeamSeasonStatsRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresTeamSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeason2` | `src/SportsDataIo/Models/TeamSeason2.cs` |
| `MlbV3ScoresTeamSeasonStatsError` | `src/SportsDataIo/Errors/MlbV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3ScoresTransactions

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3ScoresTransactions(MlbV3ScoresTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Transaction>`
- **Error**: `ApiException<MlbV3ScoresTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3ScoresTransactionsRequest` | `src/SportsDataIo/Requests/MlbV3Scores/MlbV3ScoresTransactionsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Transaction` | `src/SportsDataIo/Models/Transaction.cs` |
| `MlbV3ScoresTransactionsError` | `src/SportsDataIo/Errors/MlbV3ScoresTransactionsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

