<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3Scores — operations

Accessor: `client.NbaV3Scores` · Source: `src/SportsDataIo/Api/NbaV3Scores.cs` · 27 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresAreGamesInProgress(NbaV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `bool`
- **Result**: `Task<ApiResult<bool, NbaV3ScoresAreGamesInProgressError>> NbaV3ScoresAreGamesInProgressAsResult(NbaV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresAreGamesInProgressRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresAreGamesInProgressRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NbaV3ScoresAreGamesInProgressError` | `src/SportsDataIo/Errors/NbaV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresDepthCharts

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresDepthCharts(NbaV3ScoresDepthChartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamDepthChartNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamDepthChartNbaApi>, NbaV3ScoresDepthChartsError>> NbaV3ScoresDepthChartsAsResult(NbaV3ScoresDepthChartsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresDepthChartsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresDepthChartsRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresDepthChartsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamDepthChartNbaApi` | `src/SportsDataIo/Models/TeamDepthChartNbaApi.cs` |
| `NbaV3ScoresDepthChartsError` | `src/SportsDataIo/Errors/NbaV3ScoresDepthChartsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresGamesBasicByDateFinal(NbaV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasicNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicNbaApi>, NbaV3ScoresGamesBasicByDateFinalError>> NbaV3ScoresGamesBasicByDateFinalAsResult(NbaV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresGamesBasicByDateFinalRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresGamesBasicByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicNbaApi` | `src/SportsDataIo/Models/ScoreBasicNbaApi.cs` |
| `NbaV3ScoresGamesBasicByDateFinalError` | `src/SportsDataIo/Errors/NbaV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresGamesBasicByDateLiveFinal(NbaV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasicNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicNbaApi>, NbaV3ScoresGamesBasicByDateLiveFinalError>> NbaV3ScoresGamesBasicByDateLiveFinalAsResult(NbaV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresGamesBasicByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresGamesBasicByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicNbaApi` | `src/SportsDataIo/Models/ScoreBasicNbaApi.cs` |
| `NbaV3ScoresGamesBasicByDateLiveFinalError` | `src/SportsDataIo/Errors/NbaV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresGamesByDateFinal(NbaV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Game>`
- **Result**: `Task<ApiResult<IReadOnlyList<Game>, NbaV3ScoresGamesByDateFinalError>> NbaV3ScoresGamesByDateFinalAsResult(NbaV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game` | `src/SportsDataIo/Models/Game.cs` |
| `NbaV3ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/NbaV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresGamesByDateLiveFinal(NbaV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Game>`
- **Result**: `Task<ApiResult<IReadOnlyList<Game>, NbaV3ScoresGamesByDateLiveFinalError>> NbaV3ScoresGamesByDateLiveFinalAsResult(NbaV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game` | `src/SportsDataIo/Models/Game.cs` |
| `NbaV3ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/NbaV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresNews(NbaV3ScoresNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<NewsNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsNbaApi>, NbaV3ScoresNewsError>> NbaV3ScoresNewsAsResult(NbaV3ScoresNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresNewsRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsNbaApi` | `src/SportsDataIo/Models/NewsNbaApi.cs` |
| `NbaV3ScoresNewsError` | `src/SportsDataIo/Errors/NbaV3ScoresNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresNewsByDate(NbaV3ScoresNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<NewsNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsNbaApi>, NbaV3ScoresNewsByDateError>> NbaV3ScoresNewsByDateAsResult(NbaV3ScoresNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresNewsByDateRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsNbaApi` | `src/SportsDataIo/Models/NewsNbaApi.cs` |
| `NbaV3ScoresNewsByDateError` | `src/SportsDataIo/Errors/NbaV3ScoresNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresPlayerDetailsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresPlayerDetailsByActive(NbaV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerNbaApi>, NbaV3ScoresPlayerDetailsByActiveError>> NbaV3ScoresPlayerDetailsByActiveAsResult(NbaV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresPlayerDetailsByActiveRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresPlayerDetailsByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerNbaApi` | `src/SportsDataIo/Models/PlayerNbaApi.cs` |
| `NbaV3ScoresPlayerDetailsByActiveError` | `src/SportsDataIo/Errors/NbaV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresPlayerDetailsByFreeAgent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresPlayerDetailsByFreeAgent(NbaV3ScoresPlayerDetailsByFreeAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerNbaApi>, NbaV3ScoresPlayerDetailsByFreeAgentError>> NbaV3ScoresPlayerDetailsByFreeAgentAsResult(NbaV3ScoresPlayerDetailsByFreeAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresPlayerDetailsByFreeAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresPlayerDetailsByFreeAgentRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresPlayerDetailsByFreeAgentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerNbaApi` | `src/SportsDataIo/Models/PlayerNbaApi.cs` |
| `NbaV3ScoresPlayerDetailsByFreeAgentError` | `src/SportsDataIo/Errors/NbaV3ScoresPlayerDetailsByFreeAgentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresPlayerDetailsByTeam(NbaV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerNbaApi>, NbaV3ScoresPlayerDetailsByTeamError>> NbaV3ScoresPlayerDetailsByTeamAsResult(NbaV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresPlayerDetailsByTeamRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresPlayerDetailsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerNbaApi` | `src/SportsDataIo/Models/PlayerNbaApi.cs` |
| `NbaV3ScoresPlayerDetailsByTeamError` | `src/SportsDataIo/Errors/NbaV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresPlayerProfilesByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresPlayerProfilesByActive(NbaV3ScoresPlayerProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasicNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicNbaApi>, NbaV3ScoresPlayerProfilesByActiveError>> NbaV3ScoresPlayerProfilesByActiveAsResult(NbaV3ScoresPlayerProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresPlayerProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresPlayerProfilesByActiveRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresPlayerProfilesByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicNbaApi` | `src/SportsDataIo/Models/PlayerBasicNbaApi.cs` |
| `NbaV3ScoresPlayerProfilesByActiveError` | `src/SportsDataIo/Errors/NbaV3ScoresPlayerProfilesByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresPlayerProfilesByFreeAgent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresPlayerProfilesByFreeAgent(NbaV3ScoresPlayerProfilesByFreeAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasicNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicNbaApi>, NbaV3ScoresPlayerProfilesByFreeAgentError>> NbaV3ScoresPlayerProfilesByFreeAgentAsResult(NbaV3ScoresPlayerProfilesByFreeAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresPlayerProfilesByFreeAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresPlayerProfilesByFreeAgentRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresPlayerProfilesByFreeAgentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicNbaApi` | `src/SportsDataIo/Models/PlayerBasicNbaApi.cs` |
| `NbaV3ScoresPlayerProfilesByFreeAgentError` | `src/SportsDataIo/Errors/NbaV3ScoresPlayerProfilesByFreeAgentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresPlayersProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresPlayersProfilesByTeam(NbaV3ScoresPlayersProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerBasicNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicNbaApi>, NbaV3ScoresPlayersProfilesByTeamError>> NbaV3ScoresPlayersProfilesByTeamAsResult(NbaV3ScoresPlayersProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresPlayersProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresPlayersProfilesByTeamRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresPlayersProfilesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicNbaApi` | `src/SportsDataIo/Models/PlayerBasicNbaApi.cs` |
| `NbaV3ScoresPlayersProfilesByTeamError` | `src/SportsDataIo/Errors/NbaV3ScoresPlayersProfilesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresReferees

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresReferees(NbaV3ScoresRefereesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<RefereeNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<RefereeNbaApi>, NbaV3ScoresRefereesError>> NbaV3ScoresRefereesAsResult(NbaV3ScoresRefereesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresRefereesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresRefereesRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresRefereesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `RefereeNbaApi` | `src/SportsDataIo/Models/RefereeNbaApi.cs` |
| `NbaV3ScoresRefereesError` | `src/SportsDataIo/Errors/NbaV3ScoresRefereesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresSchedules(NbaV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Game>`
- **Result**: `Task<ApiResult<IReadOnlyList<Game>, NbaV3ScoresSchedulesError>> NbaV3ScoresSchedulesAsResult(NbaV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresSchedulesRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Game` | `src/SportsDataIo/Models/Game.cs` |
| `NbaV3ScoresSchedulesError` | `src/SportsDataIo/Errors/NbaV3ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresSchedulesBasic(NbaV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<ScheduleBasicNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScheduleBasicNbaApi>, NbaV3ScoresSchedulesBasicError>> NbaV3ScoresSchedulesBasicAsResult(NbaV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScheduleBasicNbaApi` | `src/SportsDataIo/Models/ScheduleBasicNbaApi.cs` |
| `NbaV3ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/NbaV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresSeasonCurrent(NbaV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `Season`
- **Result**: `Task<ApiResult<Season, NbaV3ScoresSeasonCurrentError>> NbaV3ScoresSeasonCurrentAsResult(NbaV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresSeasonCurrentRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Season` | `src/SportsDataIo/Models/Season.cs` |
| `NbaV3ScoresSeasonCurrentError` | `src/SportsDataIo/Errors/NbaV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresStadiums(NbaV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<StadiumNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<StadiumNbaApi>, NbaV3ScoresStadiumsError>> NbaV3ScoresStadiumsAsResult(NbaV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresStadiumsRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresStadiumsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StadiumNbaApi` | `src/SportsDataIo/Models/StadiumNbaApi.cs` |
| `NbaV3ScoresStadiumsError` | `src/SportsDataIo/Errors/NbaV3ScoresStadiumsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresStandings(NbaV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<StandingNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<StandingNbaApi>, NbaV3ScoresStandingsError>> NbaV3ScoresStandingsAsResult(NbaV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresStandingsRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresStandingsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StandingNbaApi` | `src/SportsDataIo/Models/StandingNbaApi.cs` |
| `NbaV3ScoresStandingsError` | `src/SportsDataIo/Errors/NbaV3ScoresStandingsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresTeamGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresTeamGameLogsBySeason(NbaV3ScoresTeamGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Teamid`, `Numberofgames`
- **Returns**: `IReadOnlyList<TeamGameNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameNbaApi>, NbaV3ScoresTeamGameLogsBySeasonError>> NbaV3ScoresTeamGameLogsBySeasonAsResult(NbaV3ScoresTeamGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresTeamGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresTeamGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameNbaApi` | `src/SportsDataIo/Models/TeamGameNbaApi.cs` |
| `NbaV3ScoresTeamGameLogsBySeasonError` | `src/SportsDataIo/Errors/NbaV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresTeamGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresTeamGameStatsByDateLiveFinal(NbaV3ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGameNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameNbaApi>, NbaV3ScoresTeamGameStatsByDateLiveFinalError>> NbaV3ScoresTeamGameStatsByDateLiveFinalAsResult(NbaV3ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresTeamGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresTeamGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameNbaApi` | `src/SportsDataIo/Models/TeamGameNbaApi.cs` |
| `NbaV3ScoresTeamGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/NbaV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresTeamProfilesAll(NbaV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamNbaApi>, NbaV3ScoresTeamProfilesAllError>> NbaV3ScoresTeamProfilesAllAsResult(NbaV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresTeamProfilesAllRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresTeamProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamNbaApi` | `src/SportsDataIo/Models/TeamNbaApi.cs` |
| `NbaV3ScoresTeamProfilesAllError` | `src/SportsDataIo/Errors/NbaV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresTeamProfilesByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresTeamProfilesByActive(NbaV3ScoresTeamProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamNbaApi>, NbaV3ScoresTeamProfilesByActiveError>> NbaV3ScoresTeamProfilesByActiveAsResult(NbaV3ScoresTeamProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresTeamProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresTeamProfilesByActiveRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresTeamProfilesByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamNbaApi` | `src/SportsDataIo/Models/TeamNbaApi.cs` |
| `NbaV3ScoresTeamProfilesByActiveError` | `src/SportsDataIo/Errors/NbaV3ScoresTeamProfilesByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresTeamProfilesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresTeamProfilesBySeason(NbaV3ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamNbaApi>, NbaV3ScoresTeamProfilesBySeasonError>> NbaV3ScoresTeamProfilesBySeasonAsResult(NbaV3ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresTeamProfilesBySeasonRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresTeamProfilesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamNbaApi` | `src/SportsDataIo/Models/TeamNbaApi.cs` |
| `NbaV3ScoresTeamProfilesBySeasonError` | `src/SportsDataIo/Errors/NbaV3ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresTeamSeasonStats(NbaV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeasonNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamSeasonNbaApi>, NbaV3ScoresTeamSeasonStatsError>> NbaV3ScoresTeamSeasonStatsAsResult(NbaV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresTeamSeasonStatsRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresTeamSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeasonNbaApi` | `src/SportsDataIo/Models/TeamSeasonNbaApi.cs` |
| `NbaV3ScoresTeamSeasonStatsError` | `src/SportsDataIo/Errors/NbaV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3ScoresTransactions

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3ScoresTransactions(NbaV3ScoresTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TransactionNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TransactionNbaApi>, NbaV3ScoresTransactionsError>> NbaV3ScoresTransactionsAsResult(NbaV3ScoresTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3ScoresTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3ScoresTransactionsRequest` | `src/SportsDataIo/Requests/NbaV3Scores/NbaV3ScoresTransactionsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TransactionNbaApi` | `src/SportsDataIo/Models/TransactionNbaApi.cs` |
| `NbaV3ScoresTransactionsError` | `src/SportsDataIo/Errors/NbaV3ScoresTransactionsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

