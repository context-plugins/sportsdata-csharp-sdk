<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Stats — operations

Accessor: `client.SoccerV4Stats` · Source: `src/SportsDataIo/Api/SoccerV4Stats.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4StatsBoxScoreFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsBoxScoreFinal(SoccerV4StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`
- **Returns**: `IReadOnlyList<BoxScoreSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoreFinalError>> SoccerV4StatsBoxScoreFinalAsResult(SoccerV4StatsBoxScoreFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsBoxScoreFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsBoxScoreFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreSoccerApi` | `src/SportsDataIo/Models/BoxScoreSoccerApi.cs` |
| `SoccerV4StatsBoxScoreFinalError` | `src/SportsDataIo/Errors/SoccerV4StatsBoxScoreFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsBoxScoreLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsBoxScoreLiveFinal(SoccerV4StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Gameid`
- **Returns**: `IReadOnlyList<BoxScoreSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoreLiveFinalError>> SoccerV4StatsBoxScoreLiveFinalAsResult(SoccerV4StatsBoxScoreLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsBoxScoreLiveFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsBoxScoreLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreSoccerApi` | `src/SportsDataIo/Models/BoxScoreSoccerApi.cs` |
| `SoccerV4StatsBoxScoreLiveFinalError` | `src/SportsDataIo/Errors/SoccerV4StatsBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsBoxScoresByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsBoxScoresByDateFinal(SoccerV4StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<BoxScoreSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoresByDateFinalError>> SoccerV4StatsBoxScoresByDateFinalAsResult(SoccerV4StatsBoxScoresByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsBoxScoresByDateFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsBoxScoresByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreSoccerApi` | `src/SportsDataIo/Models/BoxScoreSoccerApi.cs` |
| `SoccerV4StatsBoxScoresByDateFinalError` | `src/SportsDataIo/Errors/SoccerV4StatsBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsBoxScoresByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsBoxScoresByDateLiveFinal(SoccerV4StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<BoxScoreSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoresByDateLiveFinalError>> SoccerV4StatsBoxScoresByDateLiveFinalAsResult(SoccerV4StatsBoxScoresByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsBoxScoresByDateLiveFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsBoxScoresByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreSoccerApi` | `src/SportsDataIo/Models/BoxScoreSoccerApi.cs` |
| `SoccerV4StatsBoxScoresByDateLiveFinalError` | `src/SportsDataIo/Errors/SoccerV4StatsBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsBoxScoresDeltaByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsBoxScoresDeltaByDate(SoccerV4StatsBoxScoresDeltaByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`, `Minutes`
- **Returns**: `IReadOnlyList<BoxScoreSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoresDeltaByDateError>> SoccerV4StatsBoxScoresDeltaByDateAsResult(SoccerV4StatsBoxScoresDeltaByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsBoxScoresDeltaByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsBoxScoresDeltaByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsBoxScoresDeltaByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `BoxScoreSoccerApi` | `src/SportsDataIo/Models/BoxScoreSoccerApi.cs` |
| `SoccerV4StatsBoxScoresDeltaByDateError` | `src/SportsDataIo/Errors/SoccerV4StatsBoxScoresDeltaByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsFantasyPointsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsFantasyPointsByDate(SoccerV4StatsFantasyPointsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<FantasyGameSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<FantasyGameSoccerApi>, SoccerV4StatsFantasyPointsByDateError>> SoccerV4StatsFantasyPointsByDateAsResult(SoccerV4StatsFantasyPointsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsFantasyPointsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsFantasyPointsByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsFantasyPointsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyGameSoccerApi` | `src/SportsDataIo/Models/FantasyGameSoccerApi.cs` |
| `SoccerV4StatsFantasyPointsByDateError` | `src/SportsDataIo/Errors/SoccerV4StatsFantasyPointsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsLineupsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsLineupsByDate(SoccerV4StatsLineupsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<PlayerGameBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameBasic>, SoccerV4StatsLineupsByDateError>> SoccerV4StatsLineupsByDateAsResult(SoccerV4StatsLineupsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsLineupsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsLineupsByDateRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsLineupsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameBasic` | `src/SportsDataIo/Models/PlayerGameBasic.cs` |
| `SoccerV4StatsLineupsByDateError` | `src/SportsDataIo/Errors/SoccerV4StatsLineupsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsPlayerGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsPlayerGameStatsByDateFinal(SoccerV4StatsPlayerGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<PlayerGameSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameSoccerApi>, SoccerV4StatsPlayerGameStatsByDateFinalError>> SoccerV4StatsPlayerGameStatsByDateFinalAsResult(SoccerV4StatsPlayerGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsPlayerGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsPlayerGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsPlayerGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameSoccerApi` | `src/SportsDataIo/Models/PlayerGameSoccerApi.cs` |
| `SoccerV4StatsPlayerGameStatsByDateFinalError` | `src/SportsDataIo/Errors/SoccerV4StatsPlayerGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsPlayerGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsPlayerGameStatsByDateLiveFinal(SoccerV4StatsPlayerGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<PlayerGameSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameSoccerApi>, SoccerV4StatsPlayerGameStatsByDateLiveFinalError>> SoccerV4StatsPlayerGameStatsByDateLiveFinalAsResult(SoccerV4StatsPlayerGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsPlayerGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsPlayerGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsPlayerGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameSoccerApi` | `src/SportsDataIo/Models/PlayerGameSoccerApi.cs` |
| `SoccerV4StatsPlayerGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/SoccerV4StatsPlayerGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsPlayerSeasonStats(SoccerV4StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Season`
- **Returns**: `IReadOnlyList<Round>`
- **Result**: `Task<ApiResult<IReadOnlyList<Round>, SoccerV4StatsPlayerSeasonStatsError>> SoccerV4StatsPlayerSeasonStatsAsResult(SoccerV4StatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Round` | `src/SportsDataIo/Models/Round.cs` |
| `SoccerV4StatsPlayerSeasonStatsError` | `src/SportsDataIo/Errors/SoccerV4StatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### SoccerV4StatsTeamGameStatsByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4StatsTeamGameStatsByDateFinal(SoccerV4StatsTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Competition`, `Date`
- **Returns**: `IReadOnlyList<TeamGameSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameSoccerApi>, SoccerV4StatsTeamGameStatsByDateFinalError>> SoccerV4StatsTeamGameStatsByDateFinalAsResult(SoccerV4StatsTeamGameStatsByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4StatsTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4StatsTeamGameStatsByDateFinalRequest` | `src/SportsDataIo/Requests/SoccerV4Stats/SoccerV4StatsTeamGameStatsByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameSoccerApi` | `src/SportsDataIo/Models/TeamGameSoccerApi.cs` |
| `SoccerV4StatsTeamGameStatsByDateFinalError` | `src/SportsDataIo/Errors/SoccerV4StatsTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

