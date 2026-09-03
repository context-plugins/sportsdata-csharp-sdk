<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Scores — operations

Accessor: `client.NflV3Scores` · Source: `Api/NflV3Scores.cs` · 44 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresAreGamesInProgress(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `bool`
- **Error**: `SdkException<NflV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `NflV3ScoresAreGamesInProgressError` | `Errors/NflV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresByeWeeks

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresByeWeeks(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Bye>`
- **Error**: `SdkException<NflV3ScoresByeWeeksError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Bye` | `Models/Bye.cs` |
| `NflV3ScoresByeWeeksError` | `Errors/NflV3ScoresByeWeeksError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresDepthChartsAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresDepthChartsAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamDepthChart>`
- **Error**: `SdkException<NflV3ScoresDepthChartsAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamDepthChart` | `Models/TeamDepthChart.cs` |
| `NflV3ScoresDepthChartsAllError` | `Errors/NflV3ScoresDepthChartsAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresDepthChartsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresDepthChartsByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamDepthChart>`
- **Error**: `SdkException<NflV3ScoresDepthChartsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamDepthChart` | `Models/TeamDepthChart.cs` |
| `NflV3ScoresDepthChartsByActiveError` | `Errors/NflV3ScoresDepthChartsByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresDepthChartsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresDepthChartsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamDepthChartWeekly>`
- **Error**: `SdkException<NflV3ScoresDepthChartsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamDepthChartWeekly` | `Models/TeamDepthChartWeekly.cs` |
| `NflV3ScoresDepthChartsByWeekError` | `Errors/NflV3ScoresDepthChartsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresGamesBasicByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesBasicByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic>`
- **Error**: `SdkException<NflV3ScoresGamesBasicByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic` | `Models/ScoreBasic.cs` |
| `NflV3ScoresGamesBasicByWeekFinalError` | `Errors/NflV3ScoresGamesBasicByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresGamesBasicByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesBasicByWeekLiveFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic>`
- **Error**: `SdkException<NflV3ScoresGamesBasicByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic` | `Models/ScoreBasic.cs` |
| `NflV3ScoresGamesBasicByWeekLiveFinalError` | `Errors/NflV3ScoresGamesBasicByWeekLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Score>`
- **Error**: `SdkException<NflV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Score` | `Models/Score.cs` |
| `NflV3ScoresGamesByDateFinalError` | `Errors/NflV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Score>`
- **Error**: `SdkException<NflV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Score` | `Models/Score.cs` |
| `NflV3ScoresGamesByDateLiveFinalError` | `Errors/NflV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresGamesBySeasonLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesBySeasonLiveFinal(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Score>`
- **Error**: `SdkException<NflV3ScoresGamesBySeasonLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Score` | `Models/Score.cs` |
| `NflV3ScoresGamesBySeasonLiveFinalError` | `Errors/NflV3ScoresGamesBySeasonLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresGamesByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Score>`
- **Error**: `SdkException<NflV3ScoresGamesByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Score` | `Models/Score.cs` |
| `NflV3ScoresGamesByWeekFinalError` | `Errors/NflV3ScoresGamesByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresGamesByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresGamesByWeekLiveFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Score>`
- **Error**: `SdkException<NflV3ScoresGamesByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Score` | `Models/Score.cs` |
| `NflV3ScoresGamesByWeekLiveFinalError` | `Errors/NflV3ScoresGamesByWeekLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News>`
- **Error**: `SdkException<NflV3ScoresNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News` | `Models/News.cs` |
| `NflV3ScoresNewsError` | `Errors/NflV3ScoresNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News>`
- **Error**: `SdkException<NflV3ScoresNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News` | `Models/News.cs` |
| `NflV3ScoresNewsByDateError` | `Errors/NflV3ScoresNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresNewsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresNewsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News>`
- **Error**: `SdkException<NflV3ScoresNewsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News` | `Models/News.cs` |
| `NflV3ScoresNewsByTeamError` | `Errors/NflV3ScoresNewsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerDetailsAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerDetailsAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Error**: `SdkException<NflV3ScoresPlayerDetailsAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player` | `Models/Player.cs` |
| `NflV3ScoresPlayerDetailsAllError` | `Errors/NflV3ScoresPlayerDetailsAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerDetailsByFreeAgents

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerDetailsByFreeAgents(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Error**: `SdkException<NflV3ScoresPlayerDetailsByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player` | `Models/Player.cs` |
| `NflV3ScoresPlayerDetailsByFreeAgentsError` | `Errors/NflV3ScoresPlayerDetailsByFreeAgentsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerDetailsByRookieDraftYear

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerDetailsByRookieDraftYear(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Error**: `SdkException<NflV3ScoresPlayerDetailsByRookieDraftYearError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player` | `Models/Player.cs` |
| `NflV3ScoresPlayerDetailsByRookieDraftYearError` | `Errors/NflV3ScoresPlayerDetailsByRookieDraftYearError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerDetailsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerDetail>`
- **Error**: `SdkException<NflV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerDetail` | `Models/PlayerDetail.cs` |
| `NflV3ScoresPlayerDetailsByTeamError` | `Errors/NflV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerGameLogsBySeason(Format format, string season, string teamid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame>`
- **Error**: `SdkException<NflV3ScoresPlayerGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame` | `Models/TeamGame.cs` |
| `NflV3ScoresPlayerGameLogsBySeasonError` | `Errors/NflV3ScoresPlayerGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Error**: `SdkException<NflV3ScoresPlayerProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic` | `Models/PlayerBasic.cs` |
| `NflV3ScoresPlayerProfilesAllError` | `Errors/NflV3ScoresPlayerProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerProfilesByFreeAgent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerProfilesByFreeAgent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Error**: `SdkException<NflV3ScoresPlayerProfilesByFreeAgentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic` | `Models/PlayerBasic.cs` |
| `NflV3ScoresPlayerProfilesByFreeAgentError` | `Errors/NflV3ScoresPlayerProfilesByFreeAgentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerProfilesByRookieDraftYear

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerProfilesByRookieDraftYear(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Error**: `SdkException<NflV3ScoresPlayerProfilesByRookieDraftYearError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic` | `Models/PlayerBasic.cs` |
| `NflV3ScoresPlayerProfilesByRookieDraftYearError` | `Errors/NflV3ScoresPlayerProfilesByRookieDraftYearError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresPlayerProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresPlayerProfilesByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Error**: `SdkException<NflV3ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic` | `Models/PlayerBasic.cs` |
| `NflV3ScoresPlayerProfilesByTeamError` | `Errors/NflV3ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresReferees

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresReferees(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Referee>`
- **Error**: `SdkException<NflV3ScoresRefereesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Referee` | `Models/Referee.cs` |
| `NflV3ScoresRefereesError` | `Errors/NflV3ScoresRefereesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSchedules(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Schedule>`
- **Error**: `SdkException<NflV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Schedule` | `Models/Schedule.cs` |
| `NflV3ScoresSchedulesError` | `Errors/NflV3ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSchedulesBasic(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScheduleBasic>`
- **Error**: `SdkException<NflV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScheduleBasic` | `Models/ScheduleBasic.cs` |
| `NflV3ScoresSchedulesBasicError` | `Errors/NflV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresScoresByWeekSimulation

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresScoresByWeekSimulation(Format format, string numberofplays, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Score>`
- **Error**: `SdkException<NflV3ScoresScoresByWeekSimulationError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Score` | `Models/Score.cs` |
| `NflV3ScoresScoresByWeekSimulationError` | `Errors/NflV3ScoresScoresByWeekSimulationError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `int?`
- **Error**: `SdkException<NflV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `NflV3ScoresSeasonCurrentError` | `Errors/NflV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresSeasonLastCompleted

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSeasonLastCompleted(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `int?`
- **Error**: `SdkException<NflV3ScoresSeasonLastCompletedError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `NflV3ScoresSeasonLastCompletedError` | `Errors/NflV3ScoresSeasonLastCompletedError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresSeasonUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresSeasonUpcoming(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `int?`
- **Error**: `SdkException<NflV3ScoresSeasonUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `NflV3ScoresSeasonUpcomingError` | `Errors/NflV3ScoresSeasonUpcomingError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresStadiums(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Stadium>`
- **Error**: `SdkException<NflV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Stadium` | `Models/Stadium.cs` |
| `NflV3ScoresStadiumsError` | `Errors/NflV3ScoresStadiumsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresStandings(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Standing>`
- **Error**: `SdkException<NflV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Standing` | `Models/Standing.cs` |
| `NflV3ScoresStandingsError` | `Errors/NflV3ScoresStandingsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresTeamGameStatsLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamGameStatsLiveFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame>`
- **Error**: `SdkException<NflV3ScoresTeamGameStatsLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame` | `Models/TeamGame.cs` |
| `NflV3ScoresTeamGameStatsLiveFinalError` | `Errors/NflV3ScoresTeamGameStatsLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team>`
- **Error**: `SdkException<NflV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team` | `Models/Team.cs` |
| `NflV3ScoresTeamProfilesAllError` | `Errors/NflV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresTeamProfilesBasicAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamProfilesBasicAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamBasic>`
- **Error**: `SdkException<NflV3ScoresTeamProfilesBasicAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamBasic` | `Models/TeamBasic.cs` |
| `NflV3ScoresTeamProfilesBasicAllError` | `Errors/NflV3ScoresTeamProfilesBasicAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresTeamProfilesByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamProfilesByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team>`
- **Error**: `SdkException<NflV3ScoresTeamProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team` | `Models/Team.cs` |
| `NflV3ScoresTeamProfilesByActiveError` | `Errors/NflV3ScoresTeamProfilesByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresTeamProfilesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamProfilesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team>`
- **Error**: `SdkException<NflV3ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team` | `Models/Team.cs` |
| `NflV3ScoresTeamProfilesBySeasonError` | `Errors/NflV3ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTeamSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason>`
- **Error**: `SdkException<NflV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason` | `Models/TeamSeason.cs` |
| `NflV3ScoresTeamSeasonStatsError` | `Errors/NflV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresTimeframes

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTimeframes(Format format, TypeEnum type, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Timeframe>`
- **Error**: `SdkException<NflV3ScoresTimeframesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TypeEnum` | `Models/Enums/TypeEnum.cs` |
| `Timeframe` | `Models/Timeframe.cs` |
| `NflV3ScoresTimeframesError` | `Errors/NflV3ScoresTimeframesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresTransactionsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresTransactionsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Transaction>`
- **Error**: `SdkException<NflV3ScoresTransactionsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Transaction` | `Models/Transaction.cs` |
| `NflV3ScoresTransactionsByDateError` | `Errors/NflV3ScoresTransactionsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresWeekCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresWeekCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `int?`
- **Error**: `SdkException<NflV3ScoresWeekCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `NflV3ScoresWeekCurrentError` | `Errors/NflV3ScoresWeekCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresWeekLastCompleted

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresWeekLastCompleted(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `int?`
- **Error**: `SdkException<NflV3ScoresWeekLastCompletedError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `NflV3ScoresWeekLastCompletedError` | `Errors/NflV3ScoresWeekLastCompletedError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3ScoresWeekUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3ScoresWeekUpcoming(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `int?`
- **Error**: `SdkException<NflV3ScoresWeekUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `NflV3ScoresWeekUpcomingError` | `Errors/NflV3ScoresWeekUpcomingError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

