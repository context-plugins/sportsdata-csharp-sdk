<!-- Generated file — do not edit; regenerated with the SDK. -->

# CfbV3Scores — operations

Accessor: `client.CfbV3Scores` · Source: `src/SportsDataIo/Api/CfbV3Scores.cs` · 26 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CfbV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresAreGamesInProgress(CfbV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `bool`
- **Result**: `Task<ApiResult<bool, CfbV3ScoresAreGamesInProgressError>> CfbV3ScoresAreGamesInProgressAsResult(CfbV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresAreGamesInProgressRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresAreGamesInProgressRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `CfbV3ScoresAreGamesInProgressError` | `src/SportsDataIo/Errors/CfbV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresConferenceHierarchy

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresConferenceHierarchy(CfbV3ScoresConferenceHierarchyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Conference>`
- **Result**: `Task<ApiResult<IReadOnlyList<Conference>, CfbV3ScoresConferenceHierarchyError>> CfbV3ScoresConferenceHierarchyAsResult(CfbV3ScoresConferenceHierarchyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresConferenceHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresConferenceHierarchyRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresConferenceHierarchyRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Conference` | `src/SportsDataIo/Models/Conference.cs` |
| `CfbV3ScoresConferenceHierarchyError` | `src/SportsDataIo/Errors/CfbV3ScoresConferenceHierarchyError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesBasicByDateFinal(CfbV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasicCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicCfbApi>, CfbV3ScoresGamesBasicByDateFinalError>> CfbV3ScoresGamesBasicByDateFinalAsResult(CfbV3ScoresGamesBasicByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresGamesBasicByDateFinalRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresGamesBasicByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicCfbApi` | `src/SportsDataIo/Models/ScoreBasicCfbApi.cs` |
| `CfbV3ScoresGamesBasicByDateFinalError` | `src/SportsDataIo/Errors/CfbV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesBasicByDateLiveFinal(CfbV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<ScoreBasicCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicCfbApi>, CfbV3ScoresGamesBasicByDateLiveFinalError>> CfbV3ScoresGamesBasicByDateLiveFinalAsResult(CfbV3ScoresGamesBasicByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresGamesBasicByDateLiveFinalRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresGamesBasicByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicCfbApi` | `src/SportsDataIo/Models/ScoreBasicCfbApi.cs` |
| `CfbV3ScoresGamesBasicByDateLiveFinalError` | `src/SportsDataIo/Errors/CfbV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresGamesBasicByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesBasicByWeekFinal(CfbV3ScoresGamesBasicByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<ScoreBasicCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasicCfbApi>, CfbV3ScoresGamesBasicByWeekFinalError>> CfbV3ScoresGamesBasicByWeekFinalAsResult(CfbV3ScoresGamesBasicByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresGamesBasicByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresGamesBasicByWeekFinalRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresGamesBasicByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasicCfbApi` | `src/SportsDataIo/Models/ScoreBasicCfbApi.cs` |
| `CfbV3ScoresGamesBasicByWeekFinalError` | `src/SportsDataIo/Errors/CfbV3ScoresGamesBasicByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesByDateFinal(CfbV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameCfbApi>, CfbV3ScoresGamesByDateFinalError>> CfbV3ScoresGamesByDateFinalAsResult(CfbV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameCfbApi` | `src/SportsDataIo/Models/GameCfbApi.cs` |
| `CfbV3ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/CfbV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesByDateLiveFinal(CfbV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<GameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameCfbApi>, CfbV3ScoresGamesByDateLiveFinalError>> CfbV3ScoresGamesByDateLiveFinalAsResult(CfbV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameCfbApi` | `src/SportsDataIo/Models/GameCfbApi.cs` |
| `CfbV3ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/CfbV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresGamesByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesByWeekFinal(CfbV3ScoresGamesByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<GameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameCfbApi>, CfbV3ScoresGamesByWeekFinalError>> CfbV3ScoresGamesByWeekFinalAsResult(CfbV3ScoresGamesByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresGamesByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresGamesByWeekFinalRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresGamesByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameCfbApi` | `src/SportsDataIo/Models/GameCfbApi.cs` |
| `CfbV3ScoresGamesByWeekFinalError` | `src/SportsDataIo/Errors/CfbV3ScoresGamesByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresGamesByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesByWeekLiveFinal(CfbV3ScoresGamesByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<GameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameCfbApi>, CfbV3ScoresGamesByWeekLiveFinalError>> CfbV3ScoresGamesByWeekLiveFinalAsResult(CfbV3ScoresGamesByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresGamesByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresGamesByWeekLiveFinalRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresGamesByWeekLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameCfbApi` | `src/SportsDataIo/Models/GameCfbApi.cs` |
| `CfbV3ScoresGamesByWeekLiveFinalError` | `src/SportsDataIo/Errors/CfbV3ScoresGamesByWeekLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresPlayerDetailsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerDetailsByActive(CfbV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerCfbApi>, CfbV3ScoresPlayerDetailsByActiveError>> CfbV3ScoresPlayerDetailsByActiveAsResult(CfbV3ScoresPlayerDetailsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresPlayerDetailsByActiveRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresPlayerDetailsByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerCfbApi` | `src/SportsDataIo/Models/PlayerCfbApi.cs` |
| `CfbV3ScoresPlayerDetailsByActiveError` | `src/SportsDataIo/Errors/CfbV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresPlayerDetailsByActive2

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerDetailsByActive2(CfbV3ScoresPlayerDetailsByActive2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasicCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicCfbApi>, CfbV3ScoresPlayerDetailsByActive2Error>> CfbV3ScoresPlayerDetailsByActive2AsResult(CfbV3ScoresPlayerDetailsByActive2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresPlayerDetailsByActive2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresPlayerDetailsByActive2Request` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresPlayerDetailsByActive2Request.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicCfbApi` | `src/SportsDataIo/Models/PlayerBasicCfbApi.cs` |
| `CfbV3ScoresPlayerDetailsByActive2Error` | `src/SportsDataIo/Errors/CfbV3ScoresPlayerDetailsByActive2Error.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerDetailsByInjured(CfbV3ScoresPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerCfbApi>, CfbV3ScoresPlayerDetailsByInjuredError>> CfbV3ScoresPlayerDetailsByInjuredAsResult(CfbV3ScoresPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerCfbApi` | `src/SportsDataIo/Models/PlayerCfbApi.cs` |
| `CfbV3ScoresPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/CfbV3ScoresPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerDetailsByTeam(CfbV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerCfbApi>, CfbV3ScoresPlayerDetailsByTeamError>> CfbV3ScoresPlayerDetailsByTeamAsResult(CfbV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresPlayerDetailsByTeamRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresPlayerDetailsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerCfbApi` | `src/SportsDataIo/Models/PlayerCfbApi.cs` |
| `CfbV3ScoresPlayerDetailsByTeamError` | `src/SportsDataIo/Errors/CfbV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresPlayerProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerProfilesByTeam(CfbV3ScoresPlayerProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerBasicCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasicCfbApi>, CfbV3ScoresPlayerProfilesByTeamError>> CfbV3ScoresPlayerProfilesByTeamAsResult(CfbV3ScoresPlayerProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresPlayerProfilesByTeamRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresPlayerProfilesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasicCfbApi` | `src/SportsDataIo/Models/PlayerBasicCfbApi.cs` |
| `CfbV3ScoresPlayerProfilesByTeamError` | `src/SportsDataIo/Errors/CfbV3ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSchedules(CfbV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<GameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<GameCfbApi>, CfbV3ScoresSchedulesError>> CfbV3ScoresSchedulesAsResult(CfbV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresSchedulesRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `GameCfbApi` | `src/SportsDataIo/Models/GameCfbApi.cs` |
| `CfbV3ScoresSchedulesError` | `src/SportsDataIo/Errors/CfbV3ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSchedulesBasic(CfbV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<ScheduleBasicCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScheduleBasicCfbApi>, CfbV3ScoresSchedulesBasicError>> CfbV3ScoresSchedulesBasicAsResult(CfbV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScheduleBasicCfbApi` | `src/SportsDataIo/Models/ScheduleBasicCfbApi.cs` |
| `CfbV3ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/CfbV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSeasonCurrent(CfbV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `int`
- **Result**: `Task<ApiResult<int, CfbV3ScoresSeasonCurrentError>> CfbV3ScoresSeasonCurrentAsResult(CfbV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresSeasonCurrentRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `CfbV3ScoresSeasonCurrentError` | `src/SportsDataIo/Errors/CfbV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresSeasonCurrentDetails

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSeasonCurrentDetails(CfbV3ScoresSeasonCurrentDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SeasonCfbApi`
- **Result**: `Task<ApiResult<SeasonCfbApi, CfbV3ScoresSeasonCurrentDetailsError>> CfbV3ScoresSeasonCurrentDetailsAsResult(CfbV3ScoresSeasonCurrentDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresSeasonCurrentDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresSeasonCurrentDetailsRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresSeasonCurrentDetailsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SeasonCfbApi` | `src/SportsDataIo/Models/SeasonCfbApi.cs` |
| `CfbV3ScoresSeasonCurrentDetailsError` | `src/SportsDataIo/Errors/CfbV3ScoresSeasonCurrentDetailsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresSeasonTypeCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSeasonTypeCurrent(CfbV3ScoresSeasonTypeCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string?`
- **Result**: `Task<ApiResult<string?, CfbV3ScoresSeasonTypeCurrentError>> CfbV3ScoresSeasonTypeCurrentAsResult(CfbV3ScoresSeasonTypeCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresSeasonTypeCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresSeasonTypeCurrentRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresSeasonTypeCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `CfbV3ScoresSeasonTypeCurrentError` | `src/SportsDataIo/Errors/CfbV3ScoresSeasonTypeCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresStadiums(CfbV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<StadiumCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<StadiumCfbApi>, CfbV3ScoresStadiumsError>> CfbV3ScoresStadiumsAsResult(CfbV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresStadiumsRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresStadiumsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StadiumCfbApi` | `src/SportsDataIo/Models/StadiumCfbApi.cs` |
| `CfbV3ScoresStadiumsError` | `src/SportsDataIo/Errors/CfbV3ScoresStadiumsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresTeamGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamGameLogsBySeason(CfbV3ScoresTeamGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Teamid`, `Numberofgames`
- **Returns**: `IReadOnlyList<TeamGameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameCfbApi>, CfbV3ScoresTeamGameLogsBySeasonError>> CfbV3ScoresTeamGameLogsBySeasonAsResult(CfbV3ScoresTeamGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresTeamGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresTeamGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameCfbApi` | `src/SportsDataIo/Models/TeamGameCfbApi.cs` |
| `CfbV3ScoresTeamGameLogsBySeasonError` | `src/SportsDataIo/Errors/CfbV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresTeamGameStatsByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamGameStatsByWeekLiveFinal(CfbV3ScoresTeamGameStatsByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<TeamGameCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGameCfbApi>, CfbV3ScoresTeamGameStatsByWeekLiveFinalError>> CfbV3ScoresTeamGameStatsByWeekLiveFinalAsResult(CfbV3ScoresTeamGameStatsByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresTeamGameStatsByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresTeamGameStatsByWeekLiveFinalRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresTeamGameStatsByWeekLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGameCfbApi` | `src/SportsDataIo/Models/TeamGameCfbApi.cs` |
| `CfbV3ScoresTeamGameStatsByWeekLiveFinalError` | `src/SportsDataIo/Errors/CfbV3ScoresTeamGameStatsByWeekLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamProfilesAll(CfbV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamCfbApi>, CfbV3ScoresTeamProfilesAllError>> CfbV3ScoresTeamProfilesAllAsResult(CfbV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresTeamProfilesAllRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresTeamProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamCfbApi` | `src/SportsDataIo/Models/TeamCfbApi.cs` |
| `CfbV3ScoresTeamProfilesAllError` | `src/SportsDataIo/Errors/CfbV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresTeamSeasonStatsStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamSeasonStatsStandings(CfbV3ScoresTeamSeasonStatsStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeasonCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamSeasonCfbApi>, CfbV3ScoresTeamSeasonStatsStandingsError>> CfbV3ScoresTeamSeasonStatsStandingsAsResult(CfbV3ScoresTeamSeasonStatsStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresTeamSeasonStatsStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresTeamSeasonStatsStandingsRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresTeamSeasonStatsStandingsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeasonCfbApi` | `src/SportsDataIo/Models/TeamSeasonCfbApi.cs` |
| `CfbV3ScoresTeamSeasonStatsStandingsError` | `src/SportsDataIo/Errors/CfbV3ScoresTeamSeasonStatsStandingsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresTeamsBasicAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamsBasicAll(CfbV3ScoresTeamsBasicAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamBasicCfbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamBasicCfbApi>, CfbV3ScoresTeamsBasicAllError>> CfbV3ScoresTeamsBasicAllAsResult(CfbV3ScoresTeamsBasicAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresTeamsBasicAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresTeamsBasicAllRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresTeamsBasicAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamBasicCfbApi` | `src/SportsDataIo/Models/TeamBasicCfbApi.cs` |
| `CfbV3ScoresTeamsBasicAllError` | `src/SportsDataIo/Errors/CfbV3ScoresTeamsBasicAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### CfbV3ScoresWeekCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresWeekCurrent(CfbV3ScoresWeekCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `int?`
- **Result**: `Task<ApiResult<int?, CfbV3ScoresWeekCurrentError>> CfbV3ScoresWeekCurrentAsResult(CfbV3ScoresWeekCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CfbV3ScoresWeekCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CfbV3ScoresWeekCurrentRequest` | `src/SportsDataIo/Requests/CfbV3Scores/CfbV3ScoresWeekCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `CfbV3ScoresWeekCurrentError` | `src/SportsDataIo/Errors/CfbV3ScoresWeekCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

