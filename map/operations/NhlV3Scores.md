<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Scores — operations

Accessor: `client.NhlV3Scores` · Source: `Api/NhlV3Scores.cs` · 27 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3ScoresAreGamesInProgress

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

- **Signature**: `NhlV3ScoresGamesBasicByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic5>`
- **Error**: `SdkException<NhlV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic5` | `Models/ScoreBasic5.cs` |
| `NhlV3ScoresGamesBasicByDateFinalError` | `Errors/NhlV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresGamesBasicByDateLiveFinal

- **Signature**: `NhlV3ScoresGamesBasicByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic5>`
- **Error**: `SdkException<NhlV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic5` | `Models/ScoreBasic5.cs` |
| `NhlV3ScoresGamesBasicByDateLiveFinalError` | `Errors/NhlV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresGamesByDateFinal

- **Signature**: `NhlV3ScoresGamesByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game8>`
- **Error**: `SdkException<NhlV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game8` | `Models/Game8.cs` |
| `NhlV3ScoresGamesByDateFinalError` | `Errors/NhlV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresGamesByDateLiveFinal

- **Signature**: `NhlV3ScoresGamesByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game8>`
- **Error**: `SdkException<NhlV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game8` | `Models/Game8.cs` |
| `NhlV3ScoresGamesByDateLiveFinalError` | `Errors/NhlV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresNews

- **Signature**: `NhlV3ScoresNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News2>`
- **Error**: `SdkException<NhlV3ScoresNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News2` | `Models/News2.cs` |
| `NhlV3ScoresNewsError` | `Errors/NhlV3ScoresNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresNewsByDate

- **Signature**: `NhlV3ScoresNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News2>`
- **Error**: `SdkException<NhlV3ScoresNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News2` | `Models/News2.cs` |
| `NhlV3ScoresNewsByDateError` | `Errors/NhlV3ScoresNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByActive

- **Signature**: `NhlV3ScoresPlayerDetailsByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player6>`
- **Error**: `SdkException<NhlV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player6` | `Models/Player6.cs` |
| `NhlV3ScoresPlayerDetailsByActiveError` | `Errors/NhlV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByActive2

- **Signature**: `NhlV3ScoresPlayerDetailsByActive2(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic5>`
- **Error**: `SdkException<NhlV3ScoresPlayerDetailsByActive2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic5` | `Models/PlayerBasic5.cs` |
| `NhlV3ScoresPlayerDetailsByActive2Error` | `Errors/NhlV3ScoresPlayerDetailsByActive2Error.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByFreeAgents

- **Signature**: `NhlV3ScoresPlayerDetailsByFreeAgents(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player6>`
- **Error**: `SdkException<NhlV3ScoresPlayerDetailsByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player6` | `Models/Player6.cs` |
| `NhlV3ScoresPlayerDetailsByFreeAgentsError` | `Errors/NhlV3ScoresPlayerDetailsByFreeAgentsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayerDetailsByFreeAgents2

- **Signature**: `NhlV3ScoresPlayerDetailsByFreeAgents2(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic5>`
- **Error**: `SdkException<NhlV3ScoresPlayerDetailsByFreeAgents2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic5` | `Models/PlayerBasic5.cs` |
| `NhlV3ScoresPlayerDetailsByFreeAgents2Error` | `Errors/NhlV3ScoresPlayerDetailsByFreeAgents2Error.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayersDetailsByTeam

- **Signature**: `NhlV3ScoresPlayersDetailsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player6>`
- **Error**: `SdkException<NhlV3ScoresPlayersDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player6` | `Models/Player6.cs` |
| `NhlV3ScoresPlayersDetailsByTeamError` | `Errors/NhlV3ScoresPlayersDetailsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresPlayersProfilesByTeam

- **Signature**: `NhlV3ScoresPlayersProfilesByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic5>`
- **Error**: `SdkException<NhlV3ScoresPlayersProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic5` | `Models/PlayerBasic5.cs` |
| `NhlV3ScoresPlayersProfilesByTeamError` | `Errors/NhlV3ScoresPlayersProfilesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresReferees

- **Signature**: `NhlV3ScoresReferees(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Referee>`
- **Error**: `SdkException<NhlV3ScoresRefereesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Referee` | `Models/Referee.cs` |
| `NhlV3ScoresRefereesError` | `Errors/NhlV3ScoresRefereesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresSchedules

- **Signature**: `NhlV3ScoresSchedules(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game8>`
- **Error**: `SdkException<NhlV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game8` | `Models/Game8.cs` |
| `NhlV3ScoresSchedulesError` | `Errors/NhlV3ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresSchedulesBasic

- **Signature**: `NhlV3ScoresSchedulesBasic(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScheduleBasic6>`
- **Error**: `SdkException<NhlV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScheduleBasic6` | `Models/ScheduleBasic6.cs` |
| `NhlV3ScoresSchedulesBasicError` | `Errors/NhlV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresSeasonCurrent

- **Signature**: `NhlV3ScoresSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Season5`
- **Error**: `SdkException<NhlV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Season5` | `Models/Season5.cs` |
| `NhlV3ScoresSeasonCurrentError` | `Errors/NhlV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresStadiums

- **Signature**: `NhlV3ScoresStadiums(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Stadium>`
- **Error**: `SdkException<NhlV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Stadium` | `Models/Stadium.cs` |
| `NhlV3ScoresStadiumsError` | `Errors/NhlV3ScoresStadiumsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresStandings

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

- **Signature**: `NhlV3ScoresTeamGameLogsBySeason(Format format, string season, string teamid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame5>`
- **Error**: `SdkException<NhlV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame5` | `Models/TeamGame5.cs` |
| `NhlV3ScoresTeamGameLogsBySeasonError` | `Errors/NhlV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamGameStatsByDateLiveFinal

- **Signature**: `NhlV3ScoresTeamGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame5>`
- **Error**: `SdkException<NhlV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame5` | `Models/TeamGame5.cs` |
| `NhlV3ScoresTeamGameStatsByDateLiveFinalError` | `Errors/NhlV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesAll

- **Signature**: `NhlV3ScoresTeamProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team6>`
- **Error**: `SdkException<NhlV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team6` | `Models/Team6.cs` |
| `NhlV3ScoresTeamProfilesAllError` | `Errors/NhlV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesByActive

- **Signature**: `NhlV3ScoresTeamProfilesByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team6>`
- **Error**: `SdkException<NhlV3ScoresTeamProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team6` | `Models/Team6.cs` |
| `NhlV3ScoresTeamProfilesByActiveError` | `Errors/NhlV3ScoresTeamProfilesByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamProfilesBySeason

- **Signature**: `NhlV3ScoresTeamProfilesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team6>`
- **Error**: `SdkException<NhlV3ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team6` | `Models/Team6.cs` |
| `NhlV3ScoresTeamProfilesBySeasonError` | `Errors/NhlV3ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTeamSeasonStats

- **Signature**: `NhlV3ScoresTeamSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason5>`
- **Error**: `SdkException<NhlV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason5` | `Models/TeamSeason5.cs` |
| `NhlV3ScoresTeamSeasonStatsError` | `Errors/NhlV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3ScoresTransactions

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

