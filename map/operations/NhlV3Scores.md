<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Scores — operations

Accessor: `client.NhlV3Scores` · Source: `src/SportsDataIo/Api/NhlV3Scores.cs` · 27 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresAreGamesInProgress(NhlV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `bool`
- **Result**: `Task<ApiResult<bool, NhlV3ScoresAreGamesInProgressError>> NhlV3ScoresAreGamesInProgressAsResult(NhlV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresAreGamesInProgressRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresAreGamesInProgressRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NhlV3ScoresAreGamesInProgressError` | `src/SportsDataIo/Errors/NhlV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresDepthChartsGoalies

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresDepthChartsGoalies(NhlV3ScoresDepthChartsGoaliesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamGoalieDepthChart>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGoalieDepthChart>, NhlV3ScoresDepthChartsGoaliesError>> NhlV3ScoresDepthChartsGoaliesAsResult(NhlV3ScoresDepthChartsGoaliesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresDepthChartsGoaliesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresDepthChartsGoaliesRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresDepthChartsGoaliesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGoalieDepthChart` | `src/SportsDataIo/Models/TeamGoalieDepthChart.cs` |
| `NhlV3ScoresDepthChartsGoaliesError` | `src/SportsDataIo/Errors/NhlV3ScoresDepthChartsGoaliesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresGamesBasicByDateFinal(NhlV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasicNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicNhlApi>, NhlV3ScoresGamesBasicByDateFinalError>> NhlV3ScoresGamesBasicByDateFinalAsResult(NhlV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresGamesBasicByDateFinalRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresGamesBasicByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicNhlApi` | `src/SportsDataIo/Models/ScoreBasicNhlApi.cs` |
| `NhlV3ScoresGamesBasicByDateFinalError` | `src/SportsDataIo/Errors/NhlV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresGamesBasicByDateLiveFinal(NhlV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasicNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicNhlApi>, NhlV3ScoresGamesBasicByDateLiveFinalError>> NhlV3ScoresGamesBasicByDateLiveFinalAsResult(NhlV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresGamesBasicByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresGamesBasicByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicNhlApi` | `src/SportsDataIo/Models/ScoreBasicNhlApi.cs` |
| `NhlV3ScoresGamesBasicByDateLiveFinalError` | `src/SportsDataIo/Errors/NhlV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresGamesByDateFinal(NhlV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameNhlApi>, NhlV3ScoresGamesByDateFinalError>> NhlV3ScoresGamesByDateFinalAsResult(NhlV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameNhlApi` | `src/SportsDataIo/Models/GameNhlApi.cs` |
| `NhlV3ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/NhlV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresGamesByDateLiveFinal(NhlV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameNhlApi>, NhlV3ScoresGamesByDateLiveFinalError>> NhlV3ScoresGamesByDateLiveFinalAsResult(NhlV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameNhlApi` | `src/SportsDataIo/Models/GameNhlApi.cs` |
| `NhlV3ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/NhlV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresNews(NhlV3ScoresNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<NewsNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsNhlApi>, NhlV3ScoresNewsError>> NhlV3ScoresNewsAsResult(NhlV3ScoresNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresNewsRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsNhlApi` | `src/SportsDataIo/Models/NewsNhlApi.cs` |
| `NhlV3ScoresNewsError` | `src/SportsDataIo/Errors/NhlV3ScoresNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresNewsByDate(NhlV3ScoresNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<NewsNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsNhlApi>, NhlV3ScoresNewsByDateError>> NhlV3ScoresNewsByDateAsResult(NhlV3ScoresNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresNewsByDateRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsNhlApi` | `src/SportsDataIo/Models/NewsNhlApi.cs` |
| `NhlV3ScoresNewsByDateError` | `src/SportsDataIo/Errors/NhlV3ScoresNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayerDetailsByActive(NhlV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerNhlApi>, NhlV3ScoresPlayerDetailsByActiveError>> NhlV3ScoresPlayerDetailsByActiveAsResult(NhlV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresPlayerDetailsByActiveRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresPlayerDetailsByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerNhlApi` | `src/SportsDataIo/Models/PlayerNhlApi.cs` |
| `NhlV3ScoresPlayerDetailsByActiveError` | `src/SportsDataIo/Errors/NhlV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByActive2

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayerDetailsByActive2(NhlV3ScoresPlayerDetailsByActive2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasicNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicNhlApi>, NhlV3ScoresPlayerDetailsByActive2Error>> NhlV3ScoresPlayerDetailsByActive2AsResult(NhlV3ScoresPlayerDetailsByActive2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresPlayerDetailsByActive2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresPlayerDetailsByActive2Request` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresPlayerDetailsByActive2Request.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicNhlApi` | `src/SportsDataIo/Models/PlayerBasicNhlApi.cs` |
| `NhlV3ScoresPlayerDetailsByActive2Error` | `src/SportsDataIo/Errors/NhlV3ScoresPlayerDetailsByActive2Error.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByFreeAgents

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayerDetailsByFreeAgents(NhlV3ScoresPlayerDetailsByFreeAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerNhlApi>, NhlV3ScoresPlayerDetailsByFreeAgentsError>> NhlV3ScoresPlayerDetailsByFreeAgentsAsResult(NhlV3ScoresPlayerDetailsByFreeAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresPlayerDetailsByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresPlayerDetailsByFreeAgentsRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresPlayerDetailsByFreeAgentsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerNhlApi` | `src/SportsDataIo/Models/PlayerNhlApi.cs` |
| `NhlV3ScoresPlayerDetailsByFreeAgentsError` | `src/SportsDataIo/Errors/NhlV3ScoresPlayerDetailsByFreeAgentsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByFreeAgents2

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayerDetailsByFreeAgents2(NhlV3ScoresPlayerDetailsByFreeAgents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasicNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicNhlApi>, NhlV3ScoresPlayerDetailsByFreeAgents2Error>> NhlV3ScoresPlayerDetailsByFreeAgents2AsResult(NhlV3ScoresPlayerDetailsByFreeAgents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresPlayerDetailsByFreeAgents2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresPlayerDetailsByFreeAgents2Request` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresPlayerDetailsByFreeAgents2Request.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicNhlApi` | `src/SportsDataIo/Models/PlayerBasicNhlApi.cs` |
| `NhlV3ScoresPlayerDetailsByFreeAgents2Error` | `src/SportsDataIo/Errors/NhlV3ScoresPlayerDetailsByFreeAgents2Error.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresPlayersDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayersDetailsByTeam(NhlV3ScoresPlayersDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerNhlApi>, NhlV3ScoresPlayersDetailsByTeamError>> NhlV3ScoresPlayersDetailsByTeamAsResult(NhlV3ScoresPlayersDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresPlayersDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresPlayersDetailsByTeamRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresPlayersDetailsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerNhlApi` | `src/SportsDataIo/Models/PlayerNhlApi.cs` |
| `NhlV3ScoresPlayersDetailsByTeamError` | `src/SportsDataIo/Errors/NhlV3ScoresPlayersDetailsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresPlayersProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayersProfilesByTeam(NhlV3ScoresPlayersProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerBasicNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicNhlApi>, NhlV3ScoresPlayersProfilesByTeamError>> NhlV3ScoresPlayersProfilesByTeamAsResult(NhlV3ScoresPlayersProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresPlayersProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresPlayersProfilesByTeamRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresPlayersProfilesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicNhlApi` | `src/SportsDataIo/Models/PlayerBasicNhlApi.cs` |
| `NhlV3ScoresPlayersProfilesByTeamError` | `src/SportsDataIo/Errors/NhlV3ScoresPlayersProfilesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresReferees

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresReferees(NhlV3ScoresRefereesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<RefereeNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<RefereeNhlApi>, NhlV3ScoresRefereesError>> NhlV3ScoresRefereesAsResult(NhlV3ScoresRefereesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresRefereesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresRefereesRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresRefereesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `RefereeNhlApi` | `src/SportsDataIo/Models/RefereeNhlApi.cs` |
| `NhlV3ScoresRefereesError` | `src/SportsDataIo/Errors/NhlV3ScoresRefereesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresSchedules(NhlV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<GameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameNhlApi>, NhlV3ScoresSchedulesError>> NhlV3ScoresSchedulesAsResult(NhlV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresSchedulesRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameNhlApi` | `src/SportsDataIo/Models/GameNhlApi.cs` |
| `NhlV3ScoresSchedulesError` | `src/SportsDataIo/Errors/NhlV3ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresSchedulesBasic(NhlV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<ScheduleBasicNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScheduleBasicNhlApi>, NhlV3ScoresSchedulesBasicError>> NhlV3ScoresSchedulesBasicAsResult(NhlV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScheduleBasicNhlApi` | `src/SportsDataIo/Models/ScheduleBasicNhlApi.cs` |
| `NhlV3ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/NhlV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresSeasonCurrent(NhlV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SeasonNhlApi`
- **Result**: `Task<ApiResult<SeasonNhlApi, NhlV3ScoresSeasonCurrentError>> NhlV3ScoresSeasonCurrentAsResult(NhlV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresSeasonCurrentRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SeasonNhlApi` | `src/SportsDataIo/Models/SeasonNhlApi.cs` |
| `NhlV3ScoresSeasonCurrentError` | `src/SportsDataIo/Errors/NhlV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresStadiums(NhlV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<StadiumNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<StadiumNhlApi>, NhlV3ScoresStadiumsError>> NhlV3ScoresStadiumsAsResult(NhlV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresStadiumsRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresStadiumsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StadiumNhlApi` | `src/SportsDataIo/Models/StadiumNhlApi.cs` |
| `NhlV3ScoresStadiumsError` | `src/SportsDataIo/Errors/NhlV3ScoresStadiumsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresStandings(NhlV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<StandingNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<StandingNhlApi>, NhlV3ScoresStandingsError>> NhlV3ScoresStandingsAsResult(NhlV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresStandingsRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresStandingsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StandingNhlApi` | `src/SportsDataIo/Models/StandingNhlApi.cs` |
| `NhlV3ScoresStandingsError` | `src/SportsDataIo/Errors/NhlV3ScoresStandingsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresTeamGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamGameLogsBySeason(NhlV3ScoresTeamGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Teamid`, `Numberofgames`
- **Returns**: `IReadOnlyList<TeamGameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameNhlApi>, NhlV3ScoresTeamGameLogsBySeasonError>> NhlV3ScoresTeamGameLogsBySeasonAsResult(NhlV3ScoresTeamGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresTeamGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresTeamGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameNhlApi` | `src/SportsDataIo/Models/TeamGameNhlApi.cs` |
| `NhlV3ScoresTeamGameLogsBySeasonError` | `src/SportsDataIo/Errors/NhlV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresTeamGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamGameStatsByDateLiveFinal(NhlV3ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TeamGameNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameNhlApi>, NhlV3ScoresTeamGameStatsByDateLiveFinalError>> NhlV3ScoresTeamGameStatsByDateLiveFinalAsResult(NhlV3ScoresTeamGameStatsByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresTeamGameStatsByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresTeamGameStatsByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameNhlApi` | `src/SportsDataIo/Models/TeamGameNhlApi.cs` |
| `NhlV3ScoresTeamGameStatsByDateLiveFinalError` | `src/SportsDataIo/Errors/NhlV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamProfilesAll(NhlV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamNhlApi>, NhlV3ScoresTeamProfilesAllError>> NhlV3ScoresTeamProfilesAllAsResult(NhlV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresTeamProfilesAllRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresTeamProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamNhlApi` | `src/SportsDataIo/Models/TeamNhlApi.cs` |
| `NhlV3ScoresTeamProfilesAllError` | `src/SportsDataIo/Errors/NhlV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamProfilesByActive(NhlV3ScoresTeamProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamNhlApi>, NhlV3ScoresTeamProfilesByActiveError>> NhlV3ScoresTeamProfilesByActiveAsResult(NhlV3ScoresTeamProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresTeamProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresTeamProfilesByActiveRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresTeamProfilesByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamNhlApi` | `src/SportsDataIo/Models/TeamNhlApi.cs` |
| `NhlV3ScoresTeamProfilesByActiveError` | `src/SportsDataIo/Errors/NhlV3ScoresTeamProfilesByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamProfilesBySeason(NhlV3ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamNhlApi>, NhlV3ScoresTeamProfilesBySeasonError>> NhlV3ScoresTeamProfilesBySeasonAsResult(NhlV3ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresTeamProfilesBySeasonRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresTeamProfilesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamNhlApi` | `src/SportsDataIo/Models/TeamNhlApi.cs` |
| `NhlV3ScoresTeamProfilesBySeasonError` | `src/SportsDataIo/Errors/NhlV3ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamSeasonStats(NhlV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeasonNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamSeasonNhlApi>, NhlV3ScoresTeamSeasonStatsError>> NhlV3ScoresTeamSeasonStatsAsResult(NhlV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresTeamSeasonStatsRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresTeamSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeasonNhlApi` | `src/SportsDataIo/Models/TeamSeasonNhlApi.cs` |
| `NhlV3ScoresTeamSeasonStatsError` | `src/SportsDataIo/Errors/NhlV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ScoresTransactions

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTransactions(NhlV3ScoresTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<TransactionNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TransactionNhlApi>, NhlV3ScoresTransactionsError>> NhlV3ScoresTransactionsAsResult(NhlV3ScoresTransactionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ScoresTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ScoresTransactionsRequest` | `src/SportsDataIo/Requests/NhlV3Scores/NhlV3ScoresTransactionsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TransactionNhlApi` | `src/SportsDataIo/Models/TransactionNhlApi.cs` |
| `NhlV3ScoresTransactionsError` | `src/SportsDataIo/Errors/NhlV3ScoresTransactionsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

