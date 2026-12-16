<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Scores — operations

Accessor: `client.SoccerV4Scores` · Source: `src/SportsDataIo/Api/SoccerV4Scores.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4ScoresAreasCountries

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresAreasCountries(SoccerV4ScoresAreasCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Area>`
- **Result**: `Task<ApiResult<IReadOnlyList<Area>, SoccerV4ScoresAreasCountriesError>> SoccerV4ScoresAreasCountriesAsResult(SoccerV4ScoresAreasCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresAreasCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresAreasCountriesRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresAreasCountriesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Area` | `src/SportsDataIo/Models/Area.cs` |
| `SoccerV4ScoresAreasCountriesError` | `src/SportsDataIo/Errors/SoccerV4ScoresAreasCountriesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresCompetitionsLeagues

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresCompetitionsLeagues(SoccerV4ScoresCompetitionsLeaguesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Competition>`
- **Result**: `Task<ApiResult<IReadOnlyList<Competition>, SoccerV4ScoresCompetitionsLeaguesError>> SoccerV4ScoresCompetitionsLeaguesAsResult(SoccerV4ScoresCompetitionsLeaguesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresCompetitionsLeaguesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresCompetitionsLeaguesRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresCompetitionsLeaguesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Competition` | `src/SportsDataIo/Models/Competition.cs` |
| `SoccerV4ScoresCompetitionsLeaguesError` | `src/SportsDataIo/Errors/SoccerV4ScoresCompetitionsLeaguesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesBasicByDateFinal(SoccerV4ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<ScoreBasicSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicSoccerApi>, SoccerV4ScoresGamesBasicByDateFinalError>> SoccerV4ScoresGamesBasicByDateFinalAsResult(SoccerV4ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresGamesBasicByDateFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresGamesBasicByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicSoccerApi` | `src/SportsDataIo/Models/ScoreBasicSoccerApi.cs` |
| `SoccerV4ScoresGamesBasicByDateFinalError` | `src/SportsDataIo/Errors/SoccerV4ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesBasicByDateLiveFinal(SoccerV4ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<ScoreBasicSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicSoccerApi>, SoccerV4ScoresGamesBasicByDateLiveFinalError>> SoccerV4ScoresGamesBasicByDateLiveFinalAsResult(SoccerV4ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresGamesBasicByDateLiveFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresGamesBasicByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicSoccerApi` | `src/SportsDataIo/Models/ScoreBasicSoccerApi.cs` |
| `SoccerV4ScoresGamesBasicByDateLiveFinalError` | `src/SportsDataIo/Errors/SoccerV4ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresGamesByCompetitionLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesByCompetitionLiveFinal(SoccerV4ScoresGamesByCompetitionLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`
- **Returns**: `CompetitionDetail`
- **Result**: `Task<ApiResult<CompetitionDetail, SoccerV4ScoresGamesByCompetitionLiveFinalError>> SoccerV4ScoresGamesByCompetitionLiveFinalAsResult(SoccerV4ScoresGamesByCompetitionLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresGamesByCompetitionLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresGamesByCompetitionLiveFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresGamesByCompetitionLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `CompetitionDetail` | `src/SportsDataIo/Models/CompetitionDetail.cs` |
| `SoccerV4ScoresGamesByCompetitionLiveFinalError` | `src/SportsDataIo/Errors/SoccerV4ScoresGamesByCompetitionLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesByDateFinal(SoccerV4ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<GameSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameSoccerApi>, SoccerV4ScoresGamesByDateFinalError>> SoccerV4ScoresGamesByDateFinalAsResult(SoccerV4ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameSoccerApi` | `src/SportsDataIo/Models/GameSoccerApi.cs` |
| `SoccerV4ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/SoccerV4ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesByDateLiveFinal(SoccerV4ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<GameSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameSoccerApi>, SoccerV4ScoresGamesByDateLiveFinalError>> SoccerV4ScoresGamesByDateLiveFinalAsResult(SoccerV4ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameSoccerApi` | `src/SportsDataIo/Models/GameSoccerApi.cs` |
| `SoccerV4ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/SoccerV4ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresMembershipsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresMembershipsByActive(SoccerV4ScoresMembershipsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`
- **Returns**: `IReadOnlyList<Membership>`
- **Result**: `Task<ApiResult<IReadOnlyList<Membership>, SoccerV4ScoresMembershipsByActiveError>> SoccerV4ScoresMembershipsByActiveAsResult(SoccerV4ScoresMembershipsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresMembershipsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresMembershipsByActiveRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresMembershipsByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Membership` | `src/SportsDataIo/Models/Membership.cs` |
| `SoccerV4ScoresMembershipsByActiveError` | `src/SportsDataIo/Errors/SoccerV4ScoresMembershipsByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresMembershipsByCanceled

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresMembershipsByCanceled(SoccerV4ScoresMembershipsByCanceledRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CanceledMembership`
- **Result**: `Task<ApiResult<CanceledMembership, SoccerV4ScoresMembershipsByCanceledError>> SoccerV4ScoresMembershipsByCanceledAsResult(SoccerV4ScoresMembershipsByCanceledRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresMembershipsByCanceledError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresMembershipsByCanceledRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresMembershipsByCanceledRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `CanceledMembership` | `src/SportsDataIo/Models/CanceledMembership.cs` |
| `SoccerV4ScoresMembershipsByCanceledError` | `src/SportsDataIo/Errors/SoccerV4ScoresMembershipsByCanceledError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresMembershipsByRecentlyChanged

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresMembershipsByRecentlyChanged(SoccerV4ScoresMembershipsByRecentlyChangedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Days`
- **Returns**: `IReadOnlyList<Membership>`
- **Result**: `Task<ApiResult<IReadOnlyList<Membership>, SoccerV4ScoresMembershipsByRecentlyChangedError>> SoccerV4ScoresMembershipsByRecentlyChangedAsResult(SoccerV4ScoresMembershipsByRecentlyChangedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresMembershipsByRecentlyChangedError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresMembershipsByRecentlyChangedRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresMembershipsByRecentlyChangedRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Membership` | `src/SportsDataIo/Models/Membership.cs` |
| `SoccerV4ScoresMembershipsByRecentlyChangedError` | `src/SportsDataIo/Errors/SoccerV4ScoresMembershipsByRecentlyChangedError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresMembershipsHistoricalByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresMembershipsHistoricalByTeam(SoccerV4ScoresMembershipsHistoricalByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Teamid`
- **Returns**: `IReadOnlyList<Membership>`
- **Result**: `Task<ApiResult<IReadOnlyList<Membership>, SoccerV4ScoresMembershipsHistoricalByTeamError>> SoccerV4ScoresMembershipsHistoricalByTeamAsResult(SoccerV4ScoresMembershipsHistoricalByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresMembershipsHistoricalByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresMembershipsHistoricalByTeamRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresMembershipsHistoricalByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Membership` | `src/SportsDataIo/Models/Membership.cs` |
| `SoccerV4ScoresMembershipsHistoricalByTeamError` | `src/SportsDataIo/Errors/SoccerV4ScoresMembershipsHistoricalByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresPlayerDetailsByTeam(SoccerV4ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Teamid`
- **Returns**: `IReadOnlyList<PlayerSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSoccerApi>, SoccerV4ScoresPlayerDetailsByTeamError>> SoccerV4ScoresPlayerDetailsByTeamAsResult(SoccerV4ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresPlayerDetailsByTeamRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresPlayerDetailsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSoccerApi` | `src/SportsDataIo/Models/PlayerSoccerApi.cs` |
| `SoccerV4ScoresPlayerDetailsByTeamError` | `src/SportsDataIo/Errors/SoccerV4ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresPlayerProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresPlayerProfilesByTeam(SoccerV4ScoresPlayerProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Teamid`
- **Returns**: `IReadOnlyList<PlayerBasicSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicSoccerApi>, SoccerV4ScoresPlayerProfilesByTeamError>> SoccerV4ScoresPlayerProfilesByTeamAsResult(SoccerV4ScoresPlayerProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresPlayerProfilesByTeamRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresPlayerProfilesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicSoccerApi` | `src/SportsDataIo/Models/PlayerBasicSoccerApi.cs` |
| `SoccerV4ScoresPlayerProfilesByTeamError` | `src/SportsDataIo/Errors/SoccerV4ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresSchedules(SoccerV4ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Season`
- **Returns**: `IReadOnlyList<Round>`
- **Result**: `Task<ApiResult<IReadOnlyList<Round>, SoccerV4ScoresSchedulesError>> SoccerV4ScoresSchedulesAsResult(SoccerV4ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresSchedulesRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Round` | `src/SportsDataIo/Models/Round.cs` |
| `SoccerV4ScoresSchedulesError` | `src/SportsDataIo/Errors/SoccerV4ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresSchedulesBasic(SoccerV4ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Season`
- **Returns**: `IReadOnlyList<ScheduleBasicSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScheduleBasicSoccerApi>, SoccerV4ScoresSchedulesBasicError>> SoccerV4ScoresSchedulesBasicAsResult(SoccerV4ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScheduleBasicSoccerApi` | `src/SportsDataIo/Models/ScheduleBasicSoccerApi.cs` |
| `SoccerV4ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/SoccerV4ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresStandings(SoccerV4ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Season`
- **Returns**: `IReadOnlyList<Round>`
- **Result**: `Task<ApiResult<IReadOnlyList<Round>, SoccerV4ScoresStandingsError>> SoccerV4ScoresStandingsAsResult(SoccerV4ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresStandingsRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresStandingsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Round` | `src/SportsDataIo/Models/Round.cs` |
| `SoccerV4ScoresStandingsError` | `src/SportsDataIo/Errors/SoccerV4ScoresStandingsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresTeamGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresTeamGameStatsByDateLiveFinal(SoccerV4ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<TeamGameSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameSoccerApi>, SoccerV4ScoresTeamGameStatsByDateLiveFinalError>> SoccerV4ScoresTeamGameStatsByDateLiveFinalAsResult(SoccerV4ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresTeamGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresTeamGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameSoccerApi` | `src/SportsDataIo/Models/TeamGameSoccerApi.cs` |
| `SoccerV4ScoresTeamGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/SoccerV4ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresTeamProfilesByCompetition

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresTeamProfilesByCompetition(SoccerV4ScoresTeamProfilesByCompetitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`
- **Returns**: `IReadOnlyList<TeamSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamSoccerApi>, SoccerV4ScoresTeamProfilesByCompetitionError>> SoccerV4ScoresTeamProfilesByCompetitionAsResult(SoccerV4ScoresTeamProfilesByCompetitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresTeamProfilesByCompetitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresTeamProfilesByCompetitionRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresTeamProfilesByCompetitionRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSoccerApi` | `src/SportsDataIo/Models/TeamSoccerApi.cs` |
| `SoccerV4ScoresTeamProfilesByCompetitionError` | `src/SportsDataIo/Errors/SoccerV4ScoresTeamProfilesByCompetitionError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresTeamProfilesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresTeamProfilesBySeason(SoccerV4ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Seasonid`
- **Returns**: `IReadOnlyList<SeasonTeam>`
- **Result**: `Task<ApiResult<IReadOnlyList<SeasonTeam>, SoccerV4ScoresTeamProfilesBySeasonError>> SoccerV4ScoresTeamProfilesBySeasonAsResult(SoccerV4ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresTeamProfilesBySeasonRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresTeamProfilesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SeasonTeam` | `src/SportsDataIo/Models/SeasonTeam.cs` |
| `SoccerV4ScoresTeamProfilesBySeasonError` | `src/SportsDataIo/Errors/SoccerV4ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresTeamSeasonStats(SoccerV4ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Season`
- **Returns**: `IReadOnlyList<Round>`
- **Result**: `Task<ApiResult<IReadOnlyList<Round>, SoccerV4ScoresTeamSeasonStatsError>> SoccerV4ScoresTeamSeasonStatsAsResult(SoccerV4ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresTeamSeasonStatsRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresTeamSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Round` | `src/SportsDataIo/Models/Round.cs` |
| `SoccerV4ScoresTeamSeasonStatsError` | `src/SportsDataIo/Errors/SoccerV4ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4ScoresVenues

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresVenues(SoccerV4ScoresVenuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Venue>`
- **Result**: `Task<ApiResult<IReadOnlyList<Venue>, SoccerV4ScoresVenuesError>> SoccerV4ScoresVenuesAsResult(SoccerV4ScoresVenuesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4ScoresVenuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4ScoresVenuesRequest` | `src/SportsDataIo/Requests/SoccerV4Scores/SoccerV4ScoresVenuesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Venue` | `src/SportsDataIo/Models/Venue.cs` |
| `SoccerV4ScoresVenuesError` | `src/SportsDataIo/Errors/SoccerV4ScoresVenuesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

