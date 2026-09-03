<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Scores — operations

Accessor: `client.SoccerV4Scores` · Source: `Api/SoccerV4Scores.cs` · 21 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4ScoresAreasCountries

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresAreasCountries(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Area>`
- **Error**: `SdkException<SoccerV4ScoresAreasCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Area` | `Models/Area.cs` |
| `SoccerV4ScoresAreasCountriesError` | `Errors/SoccerV4ScoresAreasCountriesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresCompetitionsLeagues

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresCompetitionsLeagues(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Competition>`
- **Error**: `SdkException<SoccerV4ScoresCompetitionsLeaguesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Competition` | `Models/Competition.cs` |
| `SoccerV4ScoresCompetitionsLeaguesError` | `Errors/SoccerV4ScoresCompetitionsLeaguesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresGamesBasicByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesBasicByDateFinal(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic7>`
- **Error**: `SdkException<SoccerV4ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic7` | `Models/ScoreBasic7.cs` |
| `SoccerV4ScoresGamesBasicByDateFinalError` | `Errors/SoccerV4ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresGamesBasicByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesBasicByDateLiveFinal(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic7>`
- **Error**: `SdkException<SoccerV4ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic7` | `Models/ScoreBasic7.cs` |
| `SoccerV4ScoresGamesBasicByDateLiveFinalError` | `Errors/SoccerV4ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresGamesByCompetitionLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesByCompetitionLiveFinal(Format format, string competition, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `CompetitionDetail`
- **Error**: `SdkException<SoccerV4ScoresGamesByCompetitionLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `CompetitionDetail` | `Models/CompetitionDetail.cs` |
| `SoccerV4ScoresGamesByCompetitionLiveFinalError` | `Errors/SoccerV4ScoresGamesByCompetitionLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresGamesByDateFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesByDateFinal(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game17>`
- **Error**: `SdkException<SoccerV4ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game17` | `Models/Game17.cs` |
| `SoccerV4ScoresGamesByDateFinalError` | `Errors/SoccerV4ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresGamesByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresGamesByDateLiveFinal(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game17>`
- **Error**: `SdkException<SoccerV4ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game17` | `Models/Game17.cs` |
| `SoccerV4ScoresGamesByDateLiveFinalError` | `Errors/SoccerV4ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresMembershipsByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresMembershipsByActive(Format format, string competition, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Membership>`
- **Error**: `SdkException<SoccerV4ScoresMembershipsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Membership` | `Models/Membership.cs` |
| `SoccerV4ScoresMembershipsByActiveError` | `Errors/SoccerV4ScoresMembershipsByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresMembershipsByCanceled

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresMembershipsByCanceled(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `CanceledMembership`
- **Error**: `SdkException<SoccerV4ScoresMembershipsByCanceledError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `CanceledMembership` | `Models/CanceledMembership.cs` |
| `SoccerV4ScoresMembershipsByCanceledError` | `Errors/SoccerV4ScoresMembershipsByCanceledError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresMembershipsByRecentlyChanged

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresMembershipsByRecentlyChanged(Format format, string competition, string days, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Membership>`
- **Error**: `SdkException<SoccerV4ScoresMembershipsByRecentlyChangedError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Membership` | `Models/Membership.cs` |
| `SoccerV4ScoresMembershipsByRecentlyChangedError` | `Errors/SoccerV4ScoresMembershipsByRecentlyChangedError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresMembershipsHistoricalByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresMembershipsHistoricalByTeam(Format format, string competition, string teamid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Membership>`
- **Error**: `SdkException<SoccerV4ScoresMembershipsHistoricalByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Membership` | `Models/Membership.cs` |
| `SoccerV4ScoresMembershipsHistoricalByTeamError` | `Errors/SoccerV4ScoresMembershipsHistoricalByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresPlayerDetailsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresPlayerDetailsByTeam(Format format, string competition, string teamid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player7>`
- **Error**: `SdkException<SoccerV4ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player7` | `Models/Player7.cs` |
| `SoccerV4ScoresPlayerDetailsByTeamError` | `Errors/SoccerV4ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresPlayerProfilesByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresPlayerProfilesByTeam(Format format, string competition, string teamid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerBasic6>`
- **Error**: `SdkException<SoccerV4ScoresPlayerProfilesByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerBasic6` | `Models/PlayerBasic6.cs` |
| `SoccerV4ScoresPlayerProfilesByTeamError` | `Errors/SoccerV4ScoresPlayerProfilesByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresSchedules(Format format, string competition, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Round>`
- **Error**: `SdkException<SoccerV4ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Round` | `Models/Round.cs` |
| `SoccerV4ScoresSchedulesError` | `Errors/SoccerV4ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresSchedulesBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresSchedulesBasic(Format format, string competition, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScheduleBasic7>`
- **Error**: `SdkException<SoccerV4ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScheduleBasic7` | `Models/ScheduleBasic7.cs` |
| `SoccerV4ScoresSchedulesBasicError` | `Errors/SoccerV4ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresStandings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresStandings(Format format, string competition, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Round>`
- **Error**: `SdkException<SoccerV4ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Round` | `Models/Round.cs` |
| `SoccerV4ScoresStandingsError` | `Errors/SoccerV4ScoresStandingsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresTeamGameStatsByDateLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresTeamGameStatsByDateLiveFinal(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame7>`
- **Error**: `SdkException<SoccerV4ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame7` | `Models/TeamGame7.cs` |
| `SoccerV4ScoresTeamGameStatsByDateLiveFinalError` | `Errors/SoccerV4ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresTeamProfilesByCompetition

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresTeamProfilesByCompetition(Format format, string competition, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team8>`
- **Error**: `SdkException<SoccerV4ScoresTeamProfilesByCompetitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team8` | `Models/Team8.cs` |
| `SoccerV4ScoresTeamProfilesByCompetitionError` | `Errors/SoccerV4ScoresTeamProfilesByCompetitionError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresTeamProfilesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresTeamProfilesBySeason(Format format, string competition, string seasonid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<SeasonTeam>`
- **Error**: `SdkException<SoccerV4ScoresTeamProfilesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `SeasonTeam` | `Models/SeasonTeam.cs` |
| `SoccerV4ScoresTeamProfilesBySeasonError` | `Errors/SoccerV4ScoresTeamProfilesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresTeamSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresTeamSeasonStats(Format format, string competition, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Round>`
- **Error**: `SdkException<SoccerV4ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Round` | `Models/Round.cs` |
| `SoccerV4ScoresTeamSeasonStatsError` | `Errors/SoccerV4ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4ScoresVenues

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4ScoresVenues(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Venue>`
- **Error**: `SdkException<SoccerV4ScoresVenuesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Venue` | `Models/Venue.cs` |
| `SoccerV4ScoresVenuesError` | `Errors/SoccerV4ScoresVenuesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

