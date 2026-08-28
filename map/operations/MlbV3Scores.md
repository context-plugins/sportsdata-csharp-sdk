<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Scores — operations

Accessor: `client.MlbV3Scores` · Source: `Api/MlbV3Scores.cs` · 26 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3ScoresAreGamesInProgress

- **Signature**: `MlbV3ScoresAreGamesInProgress(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `bool`
- **Error**: `SdkException<MlbV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `MlbV3ScoresAreGamesInProgressError` | `Errors/MlbV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresGamesBasicByDateFinal

- **Signature**: `MlbV3ScoresGamesBasicByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic2>`
- **Error**: `SdkException<MlbV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic2` | `Models/ScoreBasic2.cs` |
| `MlbV3ScoresGamesBasicByDateFinalError` | `Errors/MlbV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresGamesBasicByDateLiveFinal

- **Signature**: `MlbV3ScoresGamesBasicByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic2>`
- **Error**: `SdkException<MlbV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic2` | `Models/ScoreBasic2.cs` |
| `MlbV3ScoresGamesBasicByDateLiveFinalError` | `Errors/MlbV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresGamesByDateFinal

- **Signature**: `MlbV3ScoresGamesByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game6>`
- **Error**: `SdkException<MlbV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game6` | `Models/Game6.cs` |
| `MlbV3ScoresGamesByDateFinalError` | `Errors/MlbV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresGamesByDateLiveFinal

- **Signature**: `MlbV3ScoresGamesByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game6>`
- **Error**: `SdkException<MlbV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game6` | `Models/Game6.cs` |
| `MlbV3ScoresGamesByDateLiveFinalError` | `Errors/MlbV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresNews

- **Signature**: `MlbV3ScoresNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<MlbV3ScoresNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `MlbV3ScoresNewsError` | `Errors/MlbV3ScoresNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresNewsByDate

- **Signature**: `MlbV3ScoresNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<MlbV3ScoresNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `MlbV3ScoresNewsByDateError` | `Errors/MlbV3ScoresNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresPlayerDetailsByActive

- **Signature**: `MlbV3ScoresPlayerDetailsByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player3>`
- **Error**: `SdkException<MlbV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player3` | `Models/Player3.cs` |
| `MlbV3ScoresPlayerDetailsByActiveError` | `Errors/MlbV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresPlayerDetailsByFreeAgents

- **Signature**: `MlbV3ScoresPlayerDetailsByFreeAgents(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player3>`
- **Error**: `SdkException<MlbV3ScoresPlayerDetailsByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player3` | `Models/Player3.cs` |
| `MlbV3ScoresPlayerDetailsByFreeAgentsError` | `Errors/MlbV3ScoresPlayerDetailsByFreeAgentsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresPlayerProfilesByActive

- **Signature**: `MlbV3ScoresPlayerProfilesByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic2>`
- **Error**: `SdkException<MlbV3ScoresPlayerProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic2` | `Models/PlayerBasic2.cs` |
| `MlbV3ScoresPlayerProfilesByActiveError` | `Errors/MlbV3ScoresPlayerProfilesByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresPlayerProfilesByFreeAgents

- **Signature**: `MlbV3ScoresPlayerProfilesByFreeAgents(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic2>`
- **Error**: `SdkException<MlbV3ScoresPlayerProfilesByFreeAgentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic2` | `Models/PlayerBasic2.cs` |
| `MlbV3ScoresPlayerProfilesByFreeAgentsError` | `Errors/MlbV3ScoresPlayerProfilesByFreeAgentsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresPlayerProfilesByTeam

- **Signature**: `MlbV3ScoresPlayerProfilesByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic2>`
- **Error**: `SdkException<MlbV3ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic2` | `Models/PlayerBasic2.cs` |
| `MlbV3ScoresPlayerProfilesByTeamError` | `Errors/MlbV3ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresPlayersDetailsByTeam

- **Signature**: `MlbV3ScoresPlayersDetailsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player3>`
- **Error**: `SdkException<MlbV3ScoresPlayersDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player3` | `Models/Player3.cs` |
| `MlbV3ScoresPlayersDetailsByTeamError` | `Errors/MlbV3ScoresPlayersDetailsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresSchedules

- **Signature**: `MlbV3ScoresSchedules(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game6>`
- **Error**: `SdkException<MlbV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game6` | `Models/Game6.cs` |
| `MlbV3ScoresSchedulesError` | `Errors/MlbV3ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresSchedulesBasic

- **Signature**: `MlbV3ScoresSchedulesBasic(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScheduleBasic3>`
- **Error**: `SdkException<MlbV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScheduleBasic3` | `Models/ScheduleBasic3.cs` |
| `MlbV3ScoresSchedulesBasicError` | `Errors/MlbV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresSeasonCurrent

- **Signature**: `MlbV3ScoresSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Season4`
- **Error**: `SdkException<MlbV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Season4` | `Models/Season4.cs` |
| `MlbV3ScoresSeasonCurrentError` | `Errors/MlbV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresStadiums

- **Signature**: `MlbV3ScoresStadiums(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Stadium4>`
- **Error**: `SdkException<MlbV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Stadium4` | `Models/Stadium4.cs` |
| `MlbV3ScoresStadiumsError` | `Errors/MlbV3ScoresStadiumsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresStandings

- **Signature**: `MlbV3ScoresStandings(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Standing>`
- **Error**: `SdkException<MlbV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Standing` | `Models/Standing.cs` |
| `MlbV3ScoresStandingsError` | `Errors/MlbV3ScoresStandingsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresTeamGameLogsBySeason

- **Signature**: `MlbV3ScoresTeamGameLogsBySeason(Format format, string season, string teamid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame2>`
- **Error**: `SdkException<MlbV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame2` | `Models/TeamGame2.cs` |
| `MlbV3ScoresTeamGameLogsBySeasonError` | `Errors/MlbV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresTeamGameStatsByDateFinal

- **Signature**: `MlbV3ScoresTeamGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame2>`
- **Error**: `SdkException<MlbV3ScoresTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame2` | `Models/TeamGame2.cs` |
| `MlbV3ScoresTeamGameStatsByDateFinalError` | `Errors/MlbV3ScoresTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresTeamGameStatsByDateLiveFinal

- **Signature**: `MlbV3ScoresTeamGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame2>`
- **Error**: `SdkException<MlbV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame2` | `Models/TeamGame2.cs` |
| `MlbV3ScoresTeamGameStatsByDateLiveFinalError` | `Errors/MlbV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresTeamProfilesAll

- **Signature**: `MlbV3ScoresTeamProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team3>`
- **Error**: `SdkException<MlbV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team3` | `Models/Team3.cs` |
| `MlbV3ScoresTeamProfilesAllError` | `Errors/MlbV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresTeamProfilesByActive

- **Signature**: `MlbV3ScoresTeamProfilesByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team3>`
- **Error**: `SdkException<MlbV3ScoresTeamProfilesByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team3` | `Models/Team3.cs` |
| `MlbV3ScoresTeamProfilesByActiveError` | `Errors/MlbV3ScoresTeamProfilesByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresTeamProfilesBySeason

- **Signature**: `MlbV3ScoresTeamProfilesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team3>`
- **Error**: `SdkException<MlbV3ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team3` | `Models/Team3.cs` |
| `MlbV3ScoresTeamProfilesBySeasonError` | `Errors/MlbV3ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresTeamSeasonStats

- **Signature**: `MlbV3ScoresTeamSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason2>`
- **Error**: `SdkException<MlbV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason2` | `Models/TeamSeason2.cs` |
| `MlbV3ScoresTeamSeasonStatsError` | `Errors/MlbV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3ScoresTransactions

- **Signature**: `MlbV3ScoresTransactions(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Transaction>`
- **Error**: `SdkException<MlbV3ScoresTransactionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Transaction` | `Models/Transaction.cs` |
| `MlbV3ScoresTransactionsError` | `Errors/MlbV3ScoresTransactionsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

