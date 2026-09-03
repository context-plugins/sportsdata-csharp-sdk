<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Scores — operations

Accessor: `client.NhlV3Scores` · Source: `Api/NhlV3Scores.cs` · 27 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresAreGamesInProgress(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `bool`
- **Error**: `SdkException<NhlV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `NhlV3ScoresAreGamesInProgressError` | `Errors/NhlV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresDepthChartsGoalies

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresDepthChartsGoalies(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGoalieDepthChart>`
- **Error**: `SdkException<NhlV3ScoresDepthChartsGoaliesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGoalieDepthChart` | `Models/TeamGoalieDepthChart.cs` |
| `NhlV3ScoresDepthChartsGoaliesError` | `Errors/NhlV3ScoresDepthChartsGoaliesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresGamesBasicByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic3>`
- **Error**: `SdkException<NhlV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic3` | `Models/ScoreBasic3.cs` |
| `NhlV3ScoresGamesBasicByDateFinalError` | `Errors/NhlV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresGamesBasicByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic3>`
- **Error**: `SdkException<NhlV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic3` | `Models/ScoreBasic3.cs` |
| `NhlV3ScoresGamesBasicByDateLiveFinalError` | `Errors/NhlV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresGamesByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game7>`
- **Error**: `SdkException<NhlV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game7` | `Models/Game7.cs` |
| `NhlV3ScoresGamesByDateFinalError` | `Errors/NhlV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresGamesByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game7>`
- **Error**: `SdkException<NhlV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game7` | `Models/Game7.cs` |
| `NhlV3ScoresGamesByDateLiveFinalError` | `Errors/NhlV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NhlV3ScoresNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NhlV3ScoresNewsError` | `Errors/NhlV3ScoresNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NhlV3ScoresNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NhlV3ScoresNewsByDateError` | `Errors/NhlV3ScoresNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayerDetailsByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player3>`
- **Error**: `SdkException<NhlV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player3` | `Models/Player3.cs` |
| `NhlV3ScoresPlayerDetailsByActiveError` | `Errors/NhlV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByActive2

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayerDetailsByActive2(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic3>`
- **Error**: `SdkException<NhlV3ScoresPlayerDetailsByActive2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic3` | `Models/PlayerBasic3.cs` |
| `NhlV3ScoresPlayerDetailsByActive2Error` | `Errors/NhlV3ScoresPlayerDetailsByActive2Error.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByFreeAgents

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayerDetailsByFreeAgents(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player3>`
- **Error**: `SdkException<NhlV3ScoresPlayerDetailsByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player3` | `Models/Player3.cs` |
| `NhlV3ScoresPlayerDetailsByFreeAgentsError` | `Errors/NhlV3ScoresPlayerDetailsByFreeAgentsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByFreeAgents2

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayerDetailsByFreeAgents2(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic3>`
- **Error**: `SdkException<NhlV3ScoresPlayerDetailsByFreeAgents2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic3` | `Models/PlayerBasic3.cs` |
| `NhlV3ScoresPlayerDetailsByFreeAgents2Error` | `Errors/NhlV3ScoresPlayerDetailsByFreeAgents2Error.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayersDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayersDetailsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player3>`
- **Error**: `SdkException<NhlV3ScoresPlayersDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player3` | `Models/Player3.cs` |
| `NhlV3ScoresPlayersDetailsByTeamError` | `Errors/NhlV3ScoresPlayersDetailsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayersProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresPlayersProfilesByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic3>`
- **Error**: `SdkException<NhlV3ScoresPlayersProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic3` | `Models/PlayerBasic3.cs` |
| `NhlV3ScoresPlayersProfilesByTeamError` | `Errors/NhlV3ScoresPlayersProfilesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresReferees

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresReferees(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Referee1>`
- **Error**: `SdkException<NhlV3ScoresRefereesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Referee1` | `Models/Referee1.cs` |
| `NhlV3ScoresRefereesError` | `Errors/NhlV3ScoresRefereesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresSchedules(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game7>`
- **Error**: `SdkException<NhlV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game7` | `Models/Game7.cs` |
| `NhlV3ScoresSchedulesError` | `Errors/NhlV3ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresSchedulesBasic(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScheduleBasic3>`
- **Error**: `SdkException<NhlV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScheduleBasic3` | `Models/ScheduleBasic3.cs` |
| `NhlV3ScoresSchedulesBasicError` | `Errors/NhlV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Season`
- **Error**: `SdkException<NhlV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Season` | `Models/Season.cs` |
| `NhlV3ScoresSeasonCurrentError` | `Errors/NhlV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresStadiums(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Stadium1>`
- **Error**: `SdkException<NhlV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Stadium1` | `Models/Stadium1.cs` |
| `NhlV3ScoresStadiumsError` | `Errors/NhlV3ScoresStadiumsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresStandings(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Standing3>`
- **Error**: `SdkException<NhlV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Standing3` | `Models/Standing3.cs` |
| `NhlV3ScoresStandingsError` | `Errors/NhlV3ScoresStandingsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamGameLogsBySeason(Format format, string season, string teamid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame3>`
- **Error**: `SdkException<NhlV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame3` | `Models/TeamGame3.cs` |
| `NhlV3ScoresTeamGameLogsBySeasonError` | `Errors/NhlV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame3>`
- **Error**: `SdkException<NhlV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame3` | `Models/TeamGame3.cs` |
| `NhlV3ScoresTeamGameStatsByDateLiveFinalError` | `Errors/NhlV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team3>`
- **Error**: `SdkException<NhlV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team3` | `Models/Team3.cs` |
| `NhlV3ScoresTeamProfilesAllError` | `Errors/NhlV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamProfilesByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team3>`
- **Error**: `SdkException<NhlV3ScoresTeamProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team3` | `Models/Team3.cs` |
| `NhlV3ScoresTeamProfilesByActiveError` | `Errors/NhlV3ScoresTeamProfilesByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamProfilesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team3>`
- **Error**: `SdkException<NhlV3ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team3` | `Models/Team3.cs` |
| `NhlV3ScoresTeamProfilesBySeasonError` | `Errors/NhlV3ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTeamSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason3>`
- **Error**: `SdkException<NhlV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason3` | `Models/TeamSeason3.cs` |
| `NhlV3ScoresTeamSeasonStatsError` | `Errors/NhlV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTransactions

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ScoresTransactions(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Transaction>`
- **Error**: `SdkException<NhlV3ScoresTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Transaction` | `Models/Transaction.cs` |
| `NhlV3ScoresTransactionsError` | `Errors/NhlV3ScoresTransactionsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

