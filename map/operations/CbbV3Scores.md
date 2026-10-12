<!-- Generated file — do not edit; regenerated with the SDK. -->

# CbbV3Scores — operations

Accessor: `client.CbbV3Scores` · Source: `src/SportsDataIo/Api/CbbV3Scores.cs` · 22 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CbbV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresAreGamesInProgress(CbbV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `bool`
- **Error**: `ApiException<CbbV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresAreGamesInProgressRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresAreGamesInProgressRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `CbbV3ScoresAreGamesInProgressError` | `src/SportsDataIo/Errors/CbbV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresGamesBasicByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresGamesBasicByDate(CbbV3ScoresGamesBasicByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasic5>`
- **Error**: `ApiException<CbbV3ScoresGamesBasicByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresGamesBasicByDateRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresGamesBasicByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasic5` | `src/SportsDataIo/Models/ScoreBasic5.cs` |
| `CbbV3ScoresGamesBasicByDateError` | `src/SportsDataIo/Errors/CbbV3ScoresGamesBasicByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresGamesByDateFinal(CbbV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Game9>`
- **Error**: `ApiException<CbbV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game9` | `src/SportsDataIo/Models/Game9.cs` |
| `CbbV3ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/CbbV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresGamesByDateLiveFinal(CbbV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Game9>`
- **Error**: `ApiException<CbbV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game9` | `src/SportsDataIo/Models/Game9.cs` |
| `CbbV3ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/CbbV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresGamesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresGamesBySeason(CbbV3ScoresGamesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Game9>`
- **Error**: `ApiException<CbbV3ScoresGamesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresGamesBySeasonRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresGamesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game9` | `src/SportsDataIo/Models/Game9.cs` |
| `CbbV3ScoresGamesBySeasonError` | `src/SportsDataIo/Errors/CbbV3ScoresGamesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresGamesBySeasonFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresGamesBySeasonFinal(CbbV3ScoresGamesBySeasonFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Game9>`
- **Error**: `ApiException<CbbV3ScoresGamesBySeasonFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresGamesBySeasonFinalRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresGamesBySeasonFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game9` | `src/SportsDataIo/Models/Game9.cs` |
| `CbbV3ScoresGamesBySeasonFinalError` | `src/SportsDataIo/Errors/CbbV3ScoresGamesBySeasonFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresLeagueHierarchy

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresLeagueHierarchy(CbbV3ScoresLeagueHierarchyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Conference1>`
- **Error**: `ApiException<CbbV3ScoresLeagueHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresLeagueHierarchyRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresLeagueHierarchyRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Conference1` | `src/SportsDataIo/Models/Conference1.cs` |
| `CbbV3ScoresLeagueHierarchyError` | `src/SportsDataIo/Errors/CbbV3ScoresLeagueHierarchyError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresPlayerDetailsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresPlayerDetailsByActive(CbbV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Player5>`
- **Error**: `ApiException<CbbV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresPlayerDetailsByActiveRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresPlayerDetailsByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player5` | `src/SportsDataIo/Models/Player5.cs` |
| `CbbV3ScoresPlayerDetailsByActiveError` | `src/SportsDataIo/Errors/CbbV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresPlayerDetailsByActive2

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresPlayerDetailsByActive2(CbbV3ScoresPlayerDetailsByActive2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasic5>`
- **Error**: `ApiException<CbbV3ScoresPlayerDetailsByActive2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresPlayerDetailsByActive2Request` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresPlayerDetailsByActive2Request.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic5` | `src/SportsDataIo/Models/PlayerBasic5.cs` |
| `CbbV3ScoresPlayerDetailsByActive2Error` | `src/SportsDataIo/Errors/CbbV3ScoresPlayerDetailsByActive2Error.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresPlayerDetailsByInjured(CbbV3ScoresPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Player5>`
- **Error**: `ApiException<CbbV3ScoresPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player5` | `src/SportsDataIo/Models/Player5.cs` |
| `CbbV3ScoresPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/CbbV3ScoresPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresPlayerDetailsByTeam(CbbV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<Player5>`
- **Error**: `ApiException<CbbV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresPlayerDetailsByTeamRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresPlayerDetailsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player5` | `src/SportsDataIo/Models/Player5.cs` |
| `CbbV3ScoresPlayerDetailsByTeamError` | `src/SportsDataIo/Errors/CbbV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresPlayerProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresPlayerProfilesByTeam(CbbV3ScoresPlayerProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerBasic5>`
- **Error**: `ApiException<CbbV3ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresPlayerProfilesByTeamRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresPlayerProfilesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic5` | `src/SportsDataIo/Models/PlayerBasic5.cs` |
| `CbbV3ScoresPlayerProfilesByTeamError` | `src/SportsDataIo/Errors/CbbV3ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresSchedulesBasic(CbbV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<ScheduleBasic5>`
- **Error**: `ApiException<CbbV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScheduleBasic5` | `src/SportsDataIo/Models/ScheduleBasic5.cs` |
| `CbbV3ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/CbbV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresSchedulesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresSchedulesByTeam(CbbV3ScoresSchedulesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Team`
- **Returns**: `IReadOnlyList<Game9>`
- **Error**: `ApiException<CbbV3ScoresSchedulesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresSchedulesByTeamRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresSchedulesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game9` | `src/SportsDataIo/Models/Game9.cs` |
| `CbbV3ScoresSchedulesByTeamError` | `src/SportsDataIo/Errors/CbbV3ScoresSchedulesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresSeasonCurrent(CbbV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Season3`
- **Error**: `ApiException<CbbV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresSeasonCurrentRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Season3` | `src/SportsDataIo/Models/Season3.cs` |
| `CbbV3ScoresSeasonCurrentError` | `src/SportsDataIo/Errors/CbbV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresStadiums(CbbV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Stadium1>`
- **Error**: `ApiException<CbbV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresStadiumsRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresStadiumsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Stadium1` | `src/SportsDataIo/Models/Stadium1.cs` |
| `CbbV3ScoresStadiumsError` | `src/SportsDataIo/Errors/CbbV3ScoresStadiumsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresTeamGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresTeamGameLogsBySeason(CbbV3ScoresTeamGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Teamid`, `Numberofgames`
- **Returns**: `IReadOnlyList<TeamGame5>`
- **Error**: `ApiException<CbbV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresTeamGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresTeamGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame5` | `src/SportsDataIo/Models/TeamGame5.cs` |
| `CbbV3ScoresTeamGameLogsBySeasonError` | `src/SportsDataIo/Errors/CbbV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresTeamGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresTeamGameStatsByDateLiveFinal(CbbV3ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGame5>`
- **Error**: `ApiException<CbbV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresTeamGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresTeamGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame5` | `src/SportsDataIo/Models/TeamGame5.cs` |
| `CbbV3ScoresTeamGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/CbbV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresTeamProfilesAll(CbbV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Team5>`
- **Error**: `ApiException<CbbV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresTeamProfilesAllRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresTeamProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Team5` | `src/SportsDataIo/Models/Team5.cs` |
| `CbbV3ScoresTeamProfilesAllError` | `src/SportsDataIo/Errors/CbbV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresTeamSeasonStats(CbbV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeason5>`
- **Error**: `ApiException<CbbV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresTeamSeasonStatsRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresTeamSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeason5` | `src/SportsDataIo/Models/TeamSeason5.cs` |
| `CbbV3ScoresTeamSeasonStatsError` | `src/SportsDataIo/Errors/CbbV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresTeamsBasicAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresTeamsBasicAll(CbbV3ScoresTeamsBasicAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamBasic2>`
- **Error**: `ApiException<CbbV3ScoresTeamsBasicAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresTeamsBasicAllRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresTeamsBasicAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamBasic2` | `src/SportsDataIo/Models/TeamBasic2.cs` |
| `CbbV3ScoresTeamsBasicAllError` | `src/SportsDataIo/Errors/CbbV3ScoresTeamsBasicAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CbbV3ScoresTournamentHierarchy

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CbbV3ScoresTournamentHierarchy(CbbV3ScoresTournamentHierarchyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `Tournament`
- **Error**: `ApiException<CbbV3ScoresTournamentHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CbbV3ScoresTournamentHierarchyRequest` | `src/SportsDataIo/Requests/CbbV3Scores/CbbV3ScoresTournamentHierarchyRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Tournament` | `src/SportsDataIo/Models/Tournament.cs` |
| `CbbV3ScoresTournamentHierarchyError` | `src/SportsDataIo/Errors/CbbV3ScoresTournamentHierarchyError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

