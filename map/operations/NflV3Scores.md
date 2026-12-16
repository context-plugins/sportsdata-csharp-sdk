<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Scores — operations

Accessor: `client.NflV3Scores` · Source: `src/SportsDataIo/Api/NflV3Scores.cs` · 44 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresAreGamesInProgress(NflV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `bool`
- **Result**: `Task<ApiResult<bool, NflV3ScoresAreGamesInProgressError>> NflV3ScoresAreGamesInProgressAsResult(NflV3ScoresAreGamesInProgressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresAreGamesInProgressRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresAreGamesInProgressRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NflV3ScoresAreGamesInProgressError` | `src/SportsDataIo/Errors/NflV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresByeWeeks

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresByeWeeks(NflV3ScoresByeWeeksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Bye>`
- **Result**: `Task<ApiResult<IReadOnlyList<Bye>, NflV3ScoresByeWeeksError>> NflV3ScoresByeWeeksAsResult(NflV3ScoresByeWeeksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresByeWeeksError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresByeWeeksRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresByeWeeksRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Bye` | `src/SportsDataIo/Models/Bye.cs` |
| `NflV3ScoresByeWeeksError` | `src/SportsDataIo/Errors/NflV3ScoresByeWeeksError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresDepthChartsAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresDepthChartsAll(NflV3ScoresDepthChartsAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamDepthChart>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamDepthChart>, NflV3ScoresDepthChartsAllError>> NflV3ScoresDepthChartsAllAsResult(NflV3ScoresDepthChartsAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresDepthChartsAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresDepthChartsAllRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresDepthChartsAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamDepthChart` | `src/SportsDataIo/Models/TeamDepthChart.cs` |
| `NflV3ScoresDepthChartsAllError` | `src/SportsDataIo/Errors/NflV3ScoresDepthChartsAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresDepthChartsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresDepthChartsByActive(NflV3ScoresDepthChartsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamDepthChart>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamDepthChart>, NflV3ScoresDepthChartsByActiveError>> NflV3ScoresDepthChartsByActiveAsResult(NflV3ScoresDepthChartsByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresDepthChartsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresDepthChartsByActiveRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresDepthChartsByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamDepthChart` | `src/SportsDataIo/Models/TeamDepthChart.cs` |
| `NflV3ScoresDepthChartsByActiveError` | `src/SportsDataIo/Errors/NflV3ScoresDepthChartsByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresDepthChartsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresDepthChartsByWeek(NflV3ScoresDepthChartsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<TeamDepthChartWeekly>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamDepthChartWeekly>, NflV3ScoresDepthChartsByWeekError>> NflV3ScoresDepthChartsByWeekAsResult(NflV3ScoresDepthChartsByWeekRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresDepthChartsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresDepthChartsByWeekRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresDepthChartsByWeekRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamDepthChartWeekly` | `src/SportsDataIo/Models/TeamDepthChartWeekly.cs` |
| `NflV3ScoresDepthChartsByWeekError` | `src/SportsDataIo/Errors/NflV3ScoresDepthChartsByWeekError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresGamesBasicByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesBasicByWeekFinal(NflV3ScoresGamesBasicByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<ScoreBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasic>, NflV3ScoresGamesBasicByWeekFinalError>> NflV3ScoresGamesBasicByWeekFinalAsResult(NflV3ScoresGamesBasicByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresGamesBasicByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresGamesBasicByWeekFinalRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresGamesBasicByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasic` | `src/SportsDataIo/Models/ScoreBasic.cs` |
| `NflV3ScoresGamesBasicByWeekFinalError` | `src/SportsDataIo/Errors/NflV3ScoresGamesBasicByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresGamesBasicByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesBasicByWeekLiveFinal(NflV3ScoresGamesBasicByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<ScoreBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScoreBasic>, NflV3ScoresGamesBasicByWeekLiveFinalError>> NflV3ScoresGamesBasicByWeekLiveFinalAsResult(NflV3ScoresGamesBasicByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresGamesBasicByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresGamesBasicByWeekLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresGamesBasicByWeekLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScoreBasic` | `src/SportsDataIo/Models/ScoreBasic.cs` |
| `NflV3ScoresGamesBasicByWeekLiveFinalError` | `src/SportsDataIo/Errors/NflV3ScoresGamesBasicByWeekLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesByDateFinal(NflV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Score>`
- **Result**: `Task<ApiResult<IReadOnlyList<Score>, NflV3ScoresGamesByDateFinalError>> NflV3ScoresGamesByDateFinalAsResult(NflV3ScoresGamesByDateFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresGamesByDateFinalRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresGamesByDateFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Score` | `src/SportsDataIo/Models/Score.cs` |
| `NflV3ScoresGamesByDateFinalError` | `src/SportsDataIo/Errors/NflV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesByDateLiveFinal(NflV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Score>`
- **Result**: `Task<ApiResult<IReadOnlyList<Score>, NflV3ScoresGamesByDateLiveFinalError>> NflV3ScoresGamesByDateLiveFinalAsResult(NflV3ScoresGamesByDateLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresGamesByDateLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresGamesByDateLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Score` | `src/SportsDataIo/Models/Score.cs` |
| `NflV3ScoresGamesByDateLiveFinalError` | `src/SportsDataIo/Errors/NflV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresGamesBySeasonLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesBySeasonLiveFinal(NflV3ScoresGamesBySeasonLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Score>`
- **Result**: `Task<ApiResult<IReadOnlyList<Score>, NflV3ScoresGamesBySeasonLiveFinalError>> NflV3ScoresGamesBySeasonLiveFinalAsResult(NflV3ScoresGamesBySeasonLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresGamesBySeasonLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresGamesBySeasonLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresGamesBySeasonLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Score` | `src/SportsDataIo/Models/Score.cs` |
| `NflV3ScoresGamesBySeasonLiveFinalError` | `src/SportsDataIo/Errors/NflV3ScoresGamesBySeasonLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresGamesByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesByWeekFinal(NflV3ScoresGamesByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<Score>`
- **Result**: `Task<ApiResult<IReadOnlyList<Score>, NflV3ScoresGamesByWeekFinalError>> NflV3ScoresGamesByWeekFinalAsResult(NflV3ScoresGamesByWeekFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresGamesByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresGamesByWeekFinalRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresGamesByWeekFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Score` | `src/SportsDataIo/Models/Score.cs` |
| `NflV3ScoresGamesByWeekFinalError` | `src/SportsDataIo/Errors/NflV3ScoresGamesByWeekFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresGamesByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesByWeekLiveFinal(NflV3ScoresGamesByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<Score>`
- **Result**: `Task<ApiResult<IReadOnlyList<Score>, NflV3ScoresGamesByWeekLiveFinalError>> NflV3ScoresGamesByWeekLiveFinalAsResult(NflV3ScoresGamesByWeekLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresGamesByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresGamesByWeekLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresGamesByWeekLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Score` | `src/SportsDataIo/Models/Score.cs` |
| `NflV3ScoresGamesByWeekLiveFinalError` | `src/SportsDataIo/Errors/NflV3ScoresGamesByWeekLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresNews(NflV3ScoresNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<News>`
- **Result**: `Task<ApiResult<IReadOnlyList<News>, NflV3ScoresNewsError>> NflV3ScoresNewsAsResult(NflV3ScoresNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresNewsRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News` | `src/SportsDataIo/Models/News.cs` |
| `NflV3ScoresNewsError` | `src/SportsDataIo/Errors/NflV3ScoresNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresNewsByDate(NflV3ScoresNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<News>`
- **Result**: `Task<ApiResult<IReadOnlyList<News>, NflV3ScoresNewsByDateError>> NflV3ScoresNewsByDateAsResult(NflV3ScoresNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresNewsByDateRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News` | `src/SportsDataIo/Models/News.cs` |
| `NflV3ScoresNewsByDateError` | `src/SportsDataIo/Errors/NflV3ScoresNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresNewsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresNewsByTeam(NflV3ScoresNewsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<News>`
- **Result**: `Task<ApiResult<IReadOnlyList<News>, NflV3ScoresNewsByTeamError>> NflV3ScoresNewsByTeamAsResult(NflV3ScoresNewsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresNewsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresNewsByTeamRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresNewsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News` | `src/SportsDataIo/Models/News.cs` |
| `NflV3ScoresNewsByTeamError` | `src/SportsDataIo/Errors/NflV3ScoresNewsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerDetailsAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerDetailsAll(NflV3ScoresPlayerDetailsAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Result**: `Task<ApiResult<IReadOnlyList<Player>, NflV3ScoresPlayerDetailsAllError>> NflV3ScoresPlayerDetailsAllAsResult(NflV3ScoresPlayerDetailsAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerDetailsAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerDetailsAllRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerDetailsAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player` | `src/SportsDataIo/Models/Player.cs` |
| `NflV3ScoresPlayerDetailsAllError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerDetailsAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerDetailsByFreeAgents

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerDetailsByFreeAgents(NflV3ScoresPlayerDetailsByFreeAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Result**: `Task<ApiResult<IReadOnlyList<Player>, NflV3ScoresPlayerDetailsByFreeAgentsError>> NflV3ScoresPlayerDetailsByFreeAgentsAsResult(NflV3ScoresPlayerDetailsByFreeAgentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerDetailsByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerDetailsByFreeAgentsRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerDetailsByFreeAgentsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player` | `src/SportsDataIo/Models/Player.cs` |
| `NflV3ScoresPlayerDetailsByFreeAgentsError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerDetailsByFreeAgentsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerDetailsByRookieDraftYear

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerDetailsByRookieDraftYear(NflV3ScoresPlayerDetailsByRookieDraftYearRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Player>`
- **Result**: `Task<ApiResult<IReadOnlyList<Player>, NflV3ScoresPlayerDetailsByRookieDraftYearError>> NflV3ScoresPlayerDetailsByRookieDraftYearAsResult(NflV3ScoresPlayerDetailsByRookieDraftYearRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerDetailsByRookieDraftYearError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerDetailsByRookieDraftYearRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerDetailsByRookieDraftYearRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Player` | `src/SportsDataIo/Models/Player.cs` |
| `NflV3ScoresPlayerDetailsByRookieDraftYearError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerDetailsByRookieDraftYearError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerDetailsByTeam(NflV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerDetail>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerDetail>, NflV3ScoresPlayerDetailsByTeamError>> NflV3ScoresPlayerDetailsByTeamAsResult(NflV3ScoresPlayerDetailsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerDetailsByTeamRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerDetailsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerDetail` | `src/SportsDataIo/Models/PlayerDetail.cs` |
| `NflV3ScoresPlayerDetailsByTeamError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerGameLogsBySeason(NflV3ScoresPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Teamid`, `Numberofgames`
- **Returns**: `IReadOnlyList<TeamGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGame>, NflV3ScoresPlayerGameLogsBySeasonError>> NflV3ScoresPlayerGameLogsBySeasonAsResult(NflV3ScoresPlayerGameLogsBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerGameLogsBySeasonRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerGameLogsBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame` | `src/SportsDataIo/Models/TeamGame.cs` |
| `NflV3ScoresPlayerGameLogsBySeasonError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerProfilesAll(NflV3ScoresPlayerProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasic>, NflV3ScoresPlayerProfilesAllError>> NflV3ScoresPlayerProfilesAllAsResult(NflV3ScoresPlayerProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerProfilesAllRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic` | `src/SportsDataIo/Models/PlayerBasic.cs` |
| `NflV3ScoresPlayerProfilesAllError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerProfilesByFreeAgent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerProfilesByFreeAgent(NflV3ScoresPlayerProfilesByFreeAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasic>, NflV3ScoresPlayerProfilesByFreeAgentError>> NflV3ScoresPlayerProfilesByFreeAgentAsResult(NflV3ScoresPlayerProfilesByFreeAgentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerProfilesByFreeAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerProfilesByFreeAgentRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerProfilesByFreeAgentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic` | `src/SportsDataIo/Models/PlayerBasic.cs` |
| `NflV3ScoresPlayerProfilesByFreeAgentError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerProfilesByFreeAgentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerProfilesByRookieDraftYear

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerProfilesByRookieDraftYear(NflV3ScoresPlayerProfilesByRookieDraftYearRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasic>, NflV3ScoresPlayerProfilesByRookieDraftYearError>> NflV3ScoresPlayerProfilesByRookieDraftYearAsResult(NflV3ScoresPlayerProfilesByRookieDraftYearRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerProfilesByRookieDraftYearError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerProfilesByRookieDraftYearRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerProfilesByRookieDraftYearRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic` | `src/SportsDataIo/Models/PlayerBasic.cs` |
| `NflV3ScoresPlayerProfilesByRookieDraftYearError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerProfilesByRookieDraftYearError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresPlayerProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerProfilesByTeam(NflV3ScoresPlayerProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerBasic>, NflV3ScoresPlayerProfilesByTeamError>> NflV3ScoresPlayerProfilesByTeamAsResult(NflV3ScoresPlayerProfilesByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresPlayerProfilesByTeamRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresPlayerProfilesByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerBasic` | `src/SportsDataIo/Models/PlayerBasic.cs` |
| `NflV3ScoresPlayerProfilesByTeamError` | `src/SportsDataIo/Errors/NflV3ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresReferees

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresReferees(NflV3ScoresRefereesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Referee>`
- **Result**: `Task<ApiResult<IReadOnlyList<Referee>, NflV3ScoresRefereesError>> NflV3ScoresRefereesAsResult(NflV3ScoresRefereesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresRefereesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresRefereesRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresRefereesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Referee` | `src/SportsDataIo/Models/Referee.cs` |
| `NflV3ScoresRefereesError` | `src/SportsDataIo/Errors/NflV3ScoresRefereesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSchedules(NflV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Schedule>`
- **Result**: `Task<ApiResult<IReadOnlyList<Schedule>, NflV3ScoresSchedulesError>> NflV3ScoresSchedulesAsResult(NflV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresSchedulesRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Schedule` | `src/SportsDataIo/Models/Schedule.cs` |
| `NflV3ScoresSchedulesError` | `src/SportsDataIo/Errors/NflV3ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSchedulesBasic(NflV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<ScheduleBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<ScheduleBasic>, NflV3ScoresSchedulesBasicError>> NflV3ScoresSchedulesBasicAsResult(NflV3ScoresSchedulesBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresSchedulesBasicRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresSchedulesBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `ScheduleBasic` | `src/SportsDataIo/Models/ScheduleBasic.cs` |
| `NflV3ScoresSchedulesBasicError` | `src/SportsDataIo/Errors/NflV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresScoresByWeekSimulation

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresScoresByWeekSimulation(NflV3ScoresScoresByWeekSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Numberofplays`
- **Returns**: `IReadOnlyList<Score>`
- **Result**: `Task<ApiResult<IReadOnlyList<Score>, NflV3ScoresScoresByWeekSimulationError>> NflV3ScoresScoresByWeekSimulationAsResult(NflV3ScoresScoresByWeekSimulationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresScoresByWeekSimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresScoresByWeekSimulationRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresScoresByWeekSimulationRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Score` | `src/SportsDataIo/Models/Score.cs` |
| `NflV3ScoresScoresByWeekSimulationError` | `src/SportsDataIo/Errors/NflV3ScoresScoresByWeekSimulationError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSeasonCurrent(NflV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `int?`
- **Result**: `Task<ApiResult<int?, NflV3ScoresSeasonCurrentError>> NflV3ScoresSeasonCurrentAsResult(NflV3ScoresSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresSeasonCurrentRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NflV3ScoresSeasonCurrentError` | `src/SportsDataIo/Errors/NflV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresSeasonLastCompleted

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSeasonLastCompleted(NflV3ScoresSeasonLastCompletedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `int?`
- **Result**: `Task<ApiResult<int?, NflV3ScoresSeasonLastCompletedError>> NflV3ScoresSeasonLastCompletedAsResult(NflV3ScoresSeasonLastCompletedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresSeasonLastCompletedError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresSeasonLastCompletedRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresSeasonLastCompletedRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NflV3ScoresSeasonLastCompletedError` | `src/SportsDataIo/Errors/NflV3ScoresSeasonLastCompletedError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresSeasonUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSeasonUpcoming(NflV3ScoresSeasonUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `int?`
- **Result**: `Task<ApiResult<int?, NflV3ScoresSeasonUpcomingError>> NflV3ScoresSeasonUpcomingAsResult(NflV3ScoresSeasonUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresSeasonUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresSeasonUpcomingRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresSeasonUpcomingRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NflV3ScoresSeasonUpcomingError` | `src/SportsDataIo/Errors/NflV3ScoresSeasonUpcomingError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresStadiums(NflV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Stadium>`
- **Result**: `Task<ApiResult<IReadOnlyList<Stadium>, NflV3ScoresStadiumsError>> NflV3ScoresStadiumsAsResult(NflV3ScoresStadiumsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresStadiumsRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresStadiumsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Stadium` | `src/SportsDataIo/Models/Stadium.cs` |
| `NflV3ScoresStadiumsError` | `src/SportsDataIo/Errors/NflV3ScoresStadiumsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresStandings(NflV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Standing>`
- **Result**: `Task<ApiResult<IReadOnlyList<Standing>, NflV3ScoresStandingsError>> NflV3ScoresStandingsAsResult(NflV3ScoresStandingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresStandingsRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresStandingsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Standing` | `src/SportsDataIo/Models/Standing.cs` |
| `NflV3ScoresStandingsError` | `src/SportsDataIo/Errors/NflV3ScoresStandingsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresTeamGameStatsLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamGameStatsLiveFinal(NflV3ScoresTeamGameStatsLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`, `Week`
- **Returns**: `IReadOnlyList<TeamGame>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamGame>, NflV3ScoresTeamGameStatsLiveFinalError>> NflV3ScoresTeamGameStatsLiveFinalAsResult(NflV3ScoresTeamGameStatsLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresTeamGameStatsLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresTeamGameStatsLiveFinalRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresTeamGameStatsLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamGame` | `src/SportsDataIo/Models/TeamGame.cs` |
| `NflV3ScoresTeamGameStatsLiveFinalError` | `src/SportsDataIo/Errors/NflV3ScoresTeamGameStatsLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamProfilesAll(NflV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Team>`
- **Result**: `Task<ApiResult<IReadOnlyList<Team>, NflV3ScoresTeamProfilesAllError>> NflV3ScoresTeamProfilesAllAsResult(NflV3ScoresTeamProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresTeamProfilesAllRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresTeamProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Team` | `src/SportsDataIo/Models/Team.cs` |
| `NflV3ScoresTeamProfilesAllError` | `src/SportsDataIo/Errors/NflV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresTeamProfilesBasicAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamProfilesBasicAll(NflV3ScoresTeamProfilesBasicAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TeamBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamBasic>, NflV3ScoresTeamProfilesBasicAllError>> NflV3ScoresTeamProfilesBasicAllAsResult(NflV3ScoresTeamProfilesBasicAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresTeamProfilesBasicAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresTeamProfilesBasicAllRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresTeamProfilesBasicAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamBasic` | `src/SportsDataIo/Models/TeamBasic.cs` |
| `NflV3ScoresTeamProfilesBasicAllError` | `src/SportsDataIo/Errors/NflV3ScoresTeamProfilesBasicAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresTeamProfilesByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamProfilesByActive(NflV3ScoresTeamProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Team>`
- **Result**: `Task<ApiResult<IReadOnlyList<Team>, NflV3ScoresTeamProfilesByActiveError>> NflV3ScoresTeamProfilesByActiveAsResult(NflV3ScoresTeamProfilesByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresTeamProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresTeamProfilesByActiveRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresTeamProfilesByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Team` | `src/SportsDataIo/Models/Team.cs` |
| `NflV3ScoresTeamProfilesByActiveError` | `src/SportsDataIo/Errors/NflV3ScoresTeamProfilesByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresTeamProfilesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamProfilesBySeason(NflV3ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Team>`
- **Result**: `Task<ApiResult<IReadOnlyList<Team>, NflV3ScoresTeamProfilesBySeasonError>> NflV3ScoresTeamProfilesBySeasonAsResult(NflV3ScoresTeamProfilesBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresTeamProfilesBySeasonRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresTeamProfilesBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Team` | `src/SportsDataIo/Models/Team.cs` |
| `NflV3ScoresTeamProfilesBySeasonError` | `src/SportsDataIo/Errors/NflV3ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamSeasonStats(NflV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TeamSeason>`
- **Result**: `Task<ApiResult<IReadOnlyList<TeamSeason>, NflV3ScoresTeamSeasonStatsError>> NflV3ScoresTeamSeasonStatsAsResult(NflV3ScoresTeamSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresTeamSeasonStatsRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresTeamSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TeamSeason` | `src/SportsDataIo/Models/TeamSeason.cs` |
| `NflV3ScoresTeamSeasonStatsError` | `src/SportsDataIo/Errors/NflV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresTimeframes

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTimeframes(NflV3ScoresTimeframesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Timeframe>`
- **Result**: `Task<ApiResult<IReadOnlyList<Timeframe>, NflV3ScoresTimeframesError>> NflV3ScoresTimeframesAsResult(NflV3ScoresTimeframesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresTimeframesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresTimeframesRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresTimeframesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TypeEnum` | `src/SportsDataIo/Models/Enums/TypeEnum.cs` |
| `Timeframe` | `src/SportsDataIo/Models/Timeframe.cs` |
| `NflV3ScoresTimeframesError` | `src/SportsDataIo/Errors/NflV3ScoresTimeframesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresTransactionsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTransactionsByDate(NflV3ScoresTransactionsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<Transaction>`
- **Result**: `Task<ApiResult<IReadOnlyList<Transaction>, NflV3ScoresTransactionsByDateError>> NflV3ScoresTransactionsByDateAsResult(NflV3ScoresTransactionsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresTransactionsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresTransactionsByDateRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresTransactionsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Transaction` | `src/SportsDataIo/Models/Transaction.cs` |
| `NflV3ScoresTransactionsByDateError` | `src/SportsDataIo/Errors/NflV3ScoresTransactionsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresWeekCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresWeekCurrent(NflV3ScoresWeekCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `int?`
- **Result**: `Task<ApiResult<int?, NflV3ScoresWeekCurrentError>> NflV3ScoresWeekCurrentAsResult(NflV3ScoresWeekCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresWeekCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresWeekCurrentRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresWeekCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NflV3ScoresWeekCurrentError` | `src/SportsDataIo/Errors/NflV3ScoresWeekCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresWeekLastCompleted

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresWeekLastCompleted(NflV3ScoresWeekLastCompletedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `int?`
- **Result**: `Task<ApiResult<int?, NflV3ScoresWeekLastCompletedError>> NflV3ScoresWeekLastCompletedAsResult(NflV3ScoresWeekLastCompletedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresWeekLastCompletedError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresWeekLastCompletedRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresWeekLastCompletedRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NflV3ScoresWeekLastCompletedError` | `src/SportsDataIo/Errors/NflV3ScoresWeekLastCompletedError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3ScoresWeekUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresWeekUpcoming(NflV3ScoresWeekUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `int?`
- **Result**: `Task<ApiResult<int?, NflV3ScoresWeekUpcomingError>> NflV3ScoresWeekUpcomingAsResult(NflV3ScoresWeekUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3ScoresWeekUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3ScoresWeekUpcomingRequest` | `src/SportsDataIo/Requests/NflV3Scores/NflV3ScoresWeekUpcomingRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NflV3ScoresWeekUpcomingError` | `src/SportsDataIo/Errors/NflV3ScoresWeekUpcomingError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

