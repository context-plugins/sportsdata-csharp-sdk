<!-- Generated file — do not edit; regenerated with the SDK. -->

# CbbV3Scores — operations

Accessor: `client.CbbV3Scores` · Source: `Api/CbbV3Scores.cs` · 22 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CbbV3ScoresAreGamesInProgress

- **Signature**: `CbbV3ScoresAreGamesInProgress(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `bool`
- **Error**: `SdkException<CbbV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `CbbV3ScoresAreGamesInProgressError` | `Errors/CbbV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresGamesBasicByDate

- **Signature**: `CbbV3ScoresGamesBasicByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic>`
- **Error**: `SdkException<CbbV3ScoresGamesBasicByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic` | `Models/ScoreBasic.cs` |
| `CbbV3ScoresGamesBasicByDateError` | `Errors/CbbV3ScoresGamesBasicByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresGamesByDateFinal

- **Signature**: `CbbV3ScoresGamesByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game>`
- **Error**: `SdkException<CbbV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game` | `Models/Game.cs` |
| `CbbV3ScoresGamesByDateFinalError` | `Errors/CbbV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresGamesByDateLiveFinal

- **Signature**: `CbbV3ScoresGamesByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game>`
- **Error**: `SdkException<CbbV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game` | `Models/Game.cs` |
| `CbbV3ScoresGamesByDateLiveFinalError` | `Errors/CbbV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresGamesBySeason

- **Signature**: `CbbV3ScoresGamesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game>`
- **Error**: `SdkException<CbbV3ScoresGamesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game` | `Models/Game.cs` |
| `CbbV3ScoresGamesBySeasonError` | `Errors/CbbV3ScoresGamesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresGamesBySeasonFinal

- **Signature**: `CbbV3ScoresGamesBySeasonFinal(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game>`
- **Error**: `SdkException<CbbV3ScoresGamesBySeasonFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game` | `Models/Game.cs` |
| `CbbV3ScoresGamesBySeasonFinalError` | `Errors/CbbV3ScoresGamesBySeasonFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresLeagueHierarchy

- **Signature**: `CbbV3ScoresLeagueHierarchy(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Conference>`
- **Error**: `SdkException<CbbV3ScoresLeagueHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Conference` | `Models/Conference.cs` |
| `CbbV3ScoresLeagueHierarchyError` | `Errors/CbbV3ScoresLeagueHierarchyError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresPlayerDetailsByActive

- **Signature**: `CbbV3ScoresPlayerDetailsByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Error**: `SdkException<CbbV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player` | `Models/Player.cs` |
| `CbbV3ScoresPlayerDetailsByActiveError` | `Errors/CbbV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresPlayerDetailsByActive2

- **Signature**: `CbbV3ScoresPlayerDetailsByActive2(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Error**: `SdkException<CbbV3ScoresPlayerDetailsByActive2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic` | `Models/PlayerBasic.cs` |
| `CbbV3ScoresPlayerDetailsByActive2Error` | `Errors/CbbV3ScoresPlayerDetailsByActive2Error.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresPlayerDetailsByInjured

- **Signature**: `CbbV3ScoresPlayerDetailsByInjured(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Error**: `SdkException<CbbV3ScoresPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player` | `Models/Player.cs` |
| `CbbV3ScoresPlayerDetailsByInjuredError` | `Errors/CbbV3ScoresPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresPlayerDetailsByTeam

- **Signature**: `CbbV3ScoresPlayerDetailsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player>`
- **Error**: `SdkException<CbbV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player` | `Models/Player.cs` |
| `CbbV3ScoresPlayerDetailsByTeamError` | `Errors/CbbV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresPlayerProfilesByTeam

- **Signature**: `CbbV3ScoresPlayerProfilesByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic>`
- **Error**: `SdkException<CbbV3ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic` | `Models/PlayerBasic.cs` |
| `CbbV3ScoresPlayerProfilesByTeamError` | `Errors/CbbV3ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresSchedulesBasic

- **Signature**: `CbbV3ScoresSchedulesBasic(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScheduleBasic>`
- **Error**: `SdkException<CbbV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScheduleBasic` | `Models/ScheduleBasic.cs` |
| `CbbV3ScoresSchedulesBasicError` | `Errors/CbbV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresSchedulesByTeam

- **Signature**: `CbbV3ScoresSchedulesByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game>`
- **Error**: `SdkException<CbbV3ScoresSchedulesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game` | `Models/Game.cs` |
| `CbbV3ScoresSchedulesByTeamError` | `Errors/CbbV3ScoresSchedulesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresSeasonCurrent

- **Signature**: `CbbV3ScoresSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Season`
- **Error**: `SdkException<CbbV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Season` | `Models/Season.cs` |
| `CbbV3ScoresSeasonCurrentError` | `Errors/CbbV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresStadiums

- **Signature**: `CbbV3ScoresStadiums(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Stadium>`
- **Error**: `SdkException<CbbV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Stadium` | `Models/Stadium.cs` |
| `CbbV3ScoresStadiumsError` | `Errors/CbbV3ScoresStadiumsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresTeamGameLogsBySeason

- **Signature**: `CbbV3ScoresTeamGameLogsBySeason(Format format, string season, string teamid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame>`
- **Error**: `SdkException<CbbV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame` | `Models/TeamGame.cs` |
| `CbbV3ScoresTeamGameLogsBySeasonError` | `Errors/CbbV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresTeamGameStatsByDateLiveFinal

- **Signature**: `CbbV3ScoresTeamGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame>`
- **Error**: `SdkException<CbbV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame` | `Models/TeamGame.cs` |
| `CbbV3ScoresTeamGameStatsByDateLiveFinalError` | `Errors/CbbV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresTeamProfilesAll

- **Signature**: `CbbV3ScoresTeamProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team>`
- **Error**: `SdkException<CbbV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team` | `Models/Team.cs` |
| `CbbV3ScoresTeamProfilesAllError` | `Errors/CbbV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresTeamSeasonStats

- **Signature**: `CbbV3ScoresTeamSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason>`
- **Error**: `SdkException<CbbV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason` | `Models/TeamSeason.cs` |
| `CbbV3ScoresTeamSeasonStatsError` | `Errors/CbbV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresTeamsBasicAll

- **Signature**: `CbbV3ScoresTeamsBasicAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamBasic>`
- **Error**: `SdkException<CbbV3ScoresTeamsBasicAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamBasic` | `Models/TeamBasic.cs` |
| `CbbV3ScoresTeamsBasicAllError` | `Errors/CbbV3ScoresTeamsBasicAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CbbV3ScoresTournamentHierarchy

- **Signature**: `CbbV3ScoresTournamentHierarchy(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Tournament`
- **Error**: `SdkException<CbbV3ScoresTournamentHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Tournament` | `Models/Tournament.cs` |
| `CbbV3ScoresTournamentHierarchyError` | `Errors/CbbV3ScoresTournamentHierarchyError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

