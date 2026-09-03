<!-- Generated file — do not edit; regenerated with the SDK. -->

# CfbV3Scores — operations

Accessor: `client.CfbV3Scores` · Source: `Api/CfbV3Scores.cs` · 26 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CfbV3ScoresAreGamesInProgress

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresAreGamesInProgress(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `bool`
- **Error**: `SdkException<CfbV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `CfbV3ScoresAreGamesInProgressError` | `Errors/CfbV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresConferenceHierarchy

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresConferenceHierarchy(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Conference>`
- **Error**: `SdkException<CfbV3ScoresConferenceHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Conference` | `Models/Conference.cs` |
| `CfbV3ScoresConferenceHierarchyError` | `Errors/CfbV3ScoresConferenceHierarchyError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesBasicByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic4>`
- **Error**: `SdkException<CfbV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic4` | `Models/ScoreBasic4.cs` |
| `CfbV3ScoresGamesBasicByDateFinalError` | `Errors/CfbV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesBasicByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic4>`
- **Error**: `SdkException<CfbV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic4` | `Models/ScoreBasic4.cs` |
| `CfbV3ScoresGamesBasicByDateLiveFinalError` | `Errors/CfbV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresGamesBasicByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesBasicByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic4>`
- **Error**: `SdkException<CfbV3ScoresGamesBasicByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic4` | `Models/ScoreBasic4.cs` |
| `CfbV3ScoresGamesBasicByWeekFinalError` | `Errors/CfbV3ScoresGamesBasicByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game8>`
- **Error**: `SdkException<CfbV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game8` | `Models/Game8.cs` |
| `CfbV3ScoresGamesByDateFinalError` | `Errors/CfbV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game8>`
- **Error**: `SdkException<CfbV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game8` | `Models/Game8.cs` |
| `CfbV3ScoresGamesByDateLiveFinalError` | `Errors/CfbV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresGamesByWeekFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesByWeekFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game8>`
- **Error**: `SdkException<CfbV3ScoresGamesByWeekFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game8` | `Models/Game8.cs` |
| `CfbV3ScoresGamesByWeekFinalError` | `Errors/CfbV3ScoresGamesByWeekFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresGamesByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresGamesByWeekLiveFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game8>`
- **Error**: `SdkException<CfbV3ScoresGamesByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game8` | `Models/Game8.cs` |
| `CfbV3ScoresGamesByWeekLiveFinalError` | `Errors/CfbV3ScoresGamesByWeekLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresPlayerDetailsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerDetailsByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player4>`
- **Error**: `SdkException<CfbV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player4` | `Models/Player4.cs` |
| `CfbV3ScoresPlayerDetailsByActiveError` | `Errors/CfbV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresPlayerDetailsByActive2

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerDetailsByActive2(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic4>`
- **Error**: `SdkException<CfbV3ScoresPlayerDetailsByActive2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic4` | `Models/PlayerBasic4.cs` |
| `CfbV3ScoresPlayerDetailsByActive2Error` | `Errors/CfbV3ScoresPlayerDetailsByActive2Error.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerDetailsByInjured(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player4>`
- **Error**: `SdkException<CfbV3ScoresPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player4` | `Models/Player4.cs` |
| `CfbV3ScoresPlayerDetailsByInjuredError` | `Errors/CfbV3ScoresPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerDetailsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player4>`
- **Error**: `SdkException<CfbV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player4` | `Models/Player4.cs` |
| `CfbV3ScoresPlayerDetailsByTeamError` | `Errors/CfbV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresPlayerProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresPlayerProfilesByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic4>`
- **Error**: `SdkException<CfbV3ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic4` | `Models/PlayerBasic4.cs` |
| `CfbV3ScoresPlayerProfilesByTeamError` | `Errors/CfbV3ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSchedules(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game8>`
- **Error**: `SdkException<CfbV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game8` | `Models/Game8.cs` |
| `CfbV3ScoresSchedulesError` | `Errors/CfbV3ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSchedulesBasic(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScheduleBasic4>`
- **Error**: `SdkException<CfbV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScheduleBasic4` | `Models/ScheduleBasic4.cs` |
| `CfbV3ScoresSchedulesBasicError` | `Errors/CfbV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `int`
- **Error**: `SdkException<CfbV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `CfbV3ScoresSeasonCurrentError` | `Errors/CfbV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresSeasonCurrentDetails

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSeasonCurrentDetails(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Season2`
- **Error**: `SdkException<CfbV3ScoresSeasonCurrentDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Season2` | `Models/Season2.cs` |
| `CfbV3ScoresSeasonCurrentDetailsError` | `Errors/CfbV3ScoresSeasonCurrentDetailsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresSeasonTypeCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresSeasonTypeCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `string?`
- **Error**: `SdkException<CfbV3ScoresSeasonTypeCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `CfbV3ScoresSeasonTypeCurrentError` | `Errors/CfbV3ScoresSeasonTypeCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresStadiums

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresStadiums(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Stadium5>`
- **Error**: `SdkException<CfbV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Stadium5` | `Models/Stadium5.cs` |
| `CfbV3ScoresStadiumsError` | `Errors/CfbV3ScoresStadiumsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresTeamGameLogsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamGameLogsBySeason(Format format, string season, string teamid, string numberofgames, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame4>`
- **Error**: `SdkException<CfbV3ScoresTeamGameLogsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame4` | `Models/TeamGame4.cs` |
| `CfbV3ScoresTeamGameLogsBySeasonError` | `Errors/CfbV3ScoresTeamGameLogsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresTeamGameStatsByWeekLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamGameStatsByWeekLiveFinal(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame4>`
- **Error**: `SdkException<CfbV3ScoresTeamGameStatsByWeekLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame4` | `Models/TeamGame4.cs` |
| `CfbV3ScoresTeamGameStatsByWeekLiveFinalError` | `Errors/CfbV3ScoresTeamGameStatsByWeekLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresTeamProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team4>`
- **Error**: `SdkException<CfbV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team4` | `Models/Team4.cs` |
| `CfbV3ScoresTeamProfilesAllError` | `Errors/CfbV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresTeamSeasonStatsStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamSeasonStatsStandings(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason4>`
- **Error**: `SdkException<CfbV3ScoresTeamSeasonStatsStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason4` | `Models/TeamSeason4.cs` |
| `CfbV3ScoresTeamSeasonStatsStandingsError` | `Errors/CfbV3ScoresTeamSeasonStatsStandingsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresTeamsBasicAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresTeamsBasicAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamBasic1>`
- **Error**: `SdkException<CfbV3ScoresTeamsBasicAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamBasic1` | `Models/TeamBasic1.cs` |
| `CfbV3ScoresTeamsBasicAllError` | `Errors/CfbV3ScoresTeamsBasicAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3ScoresWeekCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `CfbV3ScoresWeekCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `int?`
- **Error**: `SdkException<CfbV3ScoresWeekCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `CfbV3ScoresWeekCurrentError` | `Errors/CfbV3ScoresWeekCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

