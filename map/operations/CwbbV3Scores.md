<!-- Generated file — do not edit; regenerated with the SDK. -->

# CwbbV3Scores — operations

Accessor: `client.CwbbV3Scores` · Source: `src/SportsDataIo/Api/CwbbV3Scores.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CwbbV3ScoresAreAnyGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CwbbV3ScoresAreAnyGamesInProgress(CwbbV3ScoresAreAnyGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `bool`
- **Error**: `ApiException<CwbbV3ScoresAreAnyGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CwbbV3ScoresAreAnyGamesInProgressRequest` | `src/SportsDataIo/Requests/CwbbV3Scores/CwbbV3ScoresAreAnyGamesInProgressRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `CwbbV3ScoresAreAnyGamesInProgressError` | `src/SportsDataIo/Errors/CwbbV3ScoresAreAnyGamesInProgressError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CwbbV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CwbbV3ScoresGamesByDateFinal(CwbbV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Game16>`
- **Error**: `ApiException<CwbbV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CwbbV3ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/CwbbV3Scores/CwbbV3ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game16` | `src/SportsDataIo/Models/Game16.cs` |
| `CwbbV3ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/CwbbV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CwbbV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CwbbV3ScoresGamesByDateLiveFinal(CwbbV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Game16>`
- **Error**: `ApiException<CwbbV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CwbbV3ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/CwbbV3Scores/CwbbV3ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game16` | `src/SportsDataIo/Models/Game16.cs` |
| `CwbbV3ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/CwbbV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CwbbV3ScoresLeagueHierarchy

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CwbbV3ScoresLeagueHierarchy(CwbbV3ScoresLeagueHierarchyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Conference2>`
- **Error**: `ApiException<CwbbV3ScoresLeagueHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CwbbV3ScoresLeagueHierarchyRequest` | `src/SportsDataIo/Requests/CwbbV3Scores/CwbbV3ScoresLeagueHierarchyRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Conference2` | `src/SportsDataIo/Models/Conference2.cs` |
| `CwbbV3ScoresLeagueHierarchyError` | `src/SportsDataIo/Errors/CwbbV3ScoresLeagueHierarchyError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CwbbV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CwbbV3ScoresSchedules(CwbbV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Game16>`
- **Error**: `ApiException<CwbbV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CwbbV3ScoresSchedulesRequest` | `src/SportsDataIo/Requests/CwbbV3Scores/CwbbV3ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game16` | `src/SportsDataIo/Models/Game16.cs` |
| `CwbbV3ScoresSchedulesError` | `src/SportsDataIo/Errors/CwbbV3ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CwbbV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CwbbV3ScoresSchedulesBasic(CwbbV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<ScheduleBasic6>`
- **Error**: `ApiException<CwbbV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CwbbV3ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/CwbbV3Scores/CwbbV3ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScheduleBasic6` | `src/SportsDataIo/Models/ScheduleBasic6.cs` |
| `CwbbV3ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/CwbbV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CwbbV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CwbbV3ScoresSeasonCurrent(CwbbV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Season5`
- **Error**: `ApiException<CwbbV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CwbbV3ScoresSeasonCurrentRequest` | `src/SportsDataIo/Requests/CwbbV3Scores/CwbbV3ScoresSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Season5` | `src/SportsDataIo/Models/Season5.cs` |
| `CwbbV3ScoresSeasonCurrentError` | `src/SportsDataIo/Errors/CwbbV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CwbbV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CwbbV3ScoresTeamProfilesAll(CwbbV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Team7>`
- **Error**: `ApiException<CwbbV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `CwbbV3ScoresTeamProfilesAllRequest` | `src/SportsDataIo/Requests/CwbbV3Scores/CwbbV3ScoresTeamProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Team7` | `src/SportsDataIo/Models/Team7.cs` |
| `CwbbV3ScoresTeamProfilesAllError` | `src/SportsDataIo/Errors/CwbbV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

