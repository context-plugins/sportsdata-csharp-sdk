<!-- Generated file — do not edit; regenerated with the SDK. -->

# WnbaV3Scores — operations

Accessor: `client.WnbaV3Scores` · Source: `Api/WnbaV3Scores.cs` · 40 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### WnbaV3ScoresAreGamesInProgress

- **Signature**: `WnbaV3ScoresAreGamesInProgress(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `bool`
- **Error**: `SdkException<WnbaV3ScoresAreGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `WnbaV3ScoresAreGamesInProgressError` | `Errors/WnbaV3ScoresAreGamesInProgressError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingEventsByDate

- **Signature**: `WnbaV3ScoresBettingEventsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent2>`
- **Error**: `SdkException<WnbaV3ScoresBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent2` | `Models/BettingEvent2.cs` |
| `WnbaV3ScoresBettingEventsByDateError` | `Errors/WnbaV3ScoresBettingEventsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingEventsBySeason

- **Signature**: `WnbaV3ScoresBettingEventsBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent2>`
- **Error**: `SdkException<WnbaV3ScoresBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent2` | `Models/BettingEvent2.cs` |
| `WnbaV3ScoresBettingEventsBySeasonError` | `Errors/WnbaV3ScoresBettingEventsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingFuturesBySeason

- **Signature**: `WnbaV3ScoresBettingFuturesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent2>`
- **Error**: `SdkException<WnbaV3ScoresBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent2` | `Models/BettingEvent2.cs` |
| `WnbaV3ScoresBettingFuturesBySeasonError` | `Errors/WnbaV3ScoresBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingFuturesBySeasonSportsbookGroup

- **Signature**: `WnbaV3ScoresBettingFuturesBySeasonSportsbookGroup(Format format, string season, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent2>`
- **Error**: `SdkException<WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent2` | `Models/BettingEvent2.cs` |
| `WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError` | `Errors/WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarket

- **Signature**: `WnbaV3ScoresBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<WnbaV3ScoresBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingMarketError` | `Errors/WnbaV3ScoresBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketSportsbookGroup

- **Signature**: `WnbaV3ScoresBettingMarketSportsbookGroup(Format format, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<WnbaV3ScoresBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingMarketSportsbookGroupError` | `Errors/WnbaV3ScoresBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByEvent

- **Signature**: `WnbaV3ScoresBettingMarketsByEvent(Format format, string eventId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<WnbaV3ScoresBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingMarketsByEventError` | `Errors/WnbaV3ScoresBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByEventSportsbookGroup

- **Signature**: `WnbaV3ScoresBettingMarketsByEventSportsbookGroup(Format format, string eventId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<WnbaV3ScoresBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingMarketsByEventSportsbookGroupError` | `Errors/WnbaV3ScoresBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByGame

- **Signature**: `WnbaV3ScoresBettingMarketsByGame(Format format, string gameId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<WnbaV3ScoresBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingMarketsByGameError` | `Errors/WnbaV3ScoresBettingMarketsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByGameSportsbookGroup

- **Signature**: `WnbaV3ScoresBettingMarketsByGameSportsbookGroup(Format format, string gameId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<WnbaV3ScoresBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingMarketsByGameSportsbookGroupError` | `Errors/WnbaV3ScoresBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByMarketType

- **Signature**: `WnbaV3ScoresBettingMarketsByMarketType(Format format, string eventId, string marketTypeId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<WnbaV3ScoresBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingMarketsByMarketTypeError` | `Errors/WnbaV3ScoresBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroup

- **Signature**: `WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroup(Format format, string eventId, string marketTypeId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError` | `Errors/WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingMetadata

- **Signature**: `WnbaV3ScoresBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection`
- **Error**: `SdkException<WnbaV3ScoresBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection` | `Models/BettingEntityMetadataCollection.cs` |
| `WnbaV3ScoresBettingMetadataError` | `Errors/WnbaV3ScoresBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingPlayerPropsByGame

- **Signature**: `WnbaV3ScoresBettingPlayerPropsByGame(Format format, string gameId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<WnbaV3ScoresBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingPlayerPropsByGameError` | `Errors/WnbaV3ScoresBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroup

- **Signature**: `WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroup(Format format, string gameId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError` | `Errors/WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBoxScoreFinal

- **Signature**: `WnbaV3ScoresBoxScoreFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore6`
- **Error**: `SdkException<WnbaV3ScoresBoxScoreFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore6` | `Models/BoxScore6.cs` |
| `WnbaV3ScoresBoxScoreFinalError` | `Errors/WnbaV3ScoresBoxScoreFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBoxScoreLiveFinal

- **Signature**: `WnbaV3ScoresBoxScoreLiveFinal(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BoxScore6`
- **Error**: `SdkException<WnbaV3ScoresBoxScoreLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore6` | `Models/BoxScore6.cs` |
| `WnbaV3ScoresBoxScoreLiveFinalError` | `Errors/WnbaV3ScoresBoxScoreLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBoxScoresByDateFinal

- **Signature**: `WnbaV3ScoresBoxScoresByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore6>`
- **Error**: `SdkException<WnbaV3ScoresBoxScoresByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore6` | `Models/BoxScore6.cs` |
| `WnbaV3ScoresBoxScoresByDateFinalError` | `Errors/WnbaV3ScoresBoxScoresByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresBoxScoresByDateLiveFinal

- **Signature**: `WnbaV3ScoresBoxScoresByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BoxScore6>`
- **Error**: `SdkException<WnbaV3ScoresBoxScoresByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BoxScore6` | `Models/BoxScore6.cs` |
| `WnbaV3ScoresBoxScoresByDateLiveFinalError` | `Errors/WnbaV3ScoresBoxScoresByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresGamesBasicByDateFinal

- **Signature**: `WnbaV3ScoresGamesBasicByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic7>`
- **Error**: `SdkException<WnbaV3ScoresGamesBasicByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic7` | `Models/ScoreBasic7.cs` |
| `WnbaV3ScoresGamesBasicByDateFinalError` | `Errors/WnbaV3ScoresGamesBasicByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresGamesBasicByDateLiveFinal

- **Signature**: `WnbaV3ScoresGamesBasicByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScoreBasic7>`
- **Error**: `SdkException<WnbaV3ScoresGamesBasicByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScoreBasic7` | `Models/ScoreBasic7.cs` |
| `WnbaV3ScoresGamesBasicByDateLiveFinalError` | `Errors/WnbaV3ScoresGamesBasicByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresGamesByDateFinal

- **Signature**: `WnbaV3ScoresGamesByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game10>`
- **Error**: `SdkException<WnbaV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game10` | `Models/Game10.cs` |
| `WnbaV3ScoresGamesByDateFinalError` | `Errors/WnbaV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresGamesByDateLiveFinal

- **Signature**: `WnbaV3ScoresGamesByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game10>`
- **Error**: `SdkException<WnbaV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game10` | `Models/Game10.cs` |
| `WnbaV3ScoresGamesByDateLiveFinalError` | `Errors/WnbaV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresPlayerDetailsByActive

- **Signature**: `WnbaV3ScoresPlayerDetailsByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player8>`
- **Error**: `SdkException<WnbaV3ScoresPlayerDetailsByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player8` | `Models/Player8.cs` |
| `WnbaV3ScoresPlayerDetailsByActiveError` | `Errors/WnbaV3ScoresPlayerDetailsByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresPlayerDetailsByTeam

- **Signature**: `WnbaV3ScoresPlayerDetailsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player8>`
- **Error**: `SdkException<WnbaV3ScoresPlayerDetailsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player8` | `Models/Player8.cs` |
| `WnbaV3ScoresPlayerDetailsByTeamError` | `Errors/WnbaV3ScoresPlayerDetailsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresPlayerSeasonStats

- **Signature**: `WnbaV3ScoresPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason8>`
- **Error**: `SdkException<WnbaV3ScoresPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason8` | `Models/PlayerSeason8.cs` |
| `WnbaV3ScoresPlayerSeasonStatsError` | `Errors/WnbaV3ScoresPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresPlayerSeasonStatsByTeam

- **Signature**: `WnbaV3ScoresPlayerSeasonStatsByTeam(Format format, string season, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason8>`
- **Error**: `SdkException<WnbaV3ScoresPlayerSeasonStatsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason8` | `Models/PlayerSeason8.cs` |
| `WnbaV3ScoresPlayerSeasonStatsByTeamError` | `Errors/WnbaV3ScoresPlayerSeasonStatsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresPreGameOddsByDate

- **Signature**: `WnbaV3ScoresPreGameOddsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo4>`
- **Error**: `SdkException<WnbaV3ScoresPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo4` | `Models/GameInfo4.cs` |
| `WnbaV3ScoresPreGameOddsByDateError` | `Errors/WnbaV3ScoresPreGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresPreGameOddsLineMovement

- **Signature**: `WnbaV3ScoresPreGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo4>`
- **Error**: `SdkException<WnbaV3ScoresPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo4` | `Models/GameInfo4.cs` |
| `WnbaV3ScoresPreGameOddsLineMovementError` | `Errors/WnbaV3ScoresPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresSchedules

- **Signature**: `WnbaV3ScoresSchedules(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game10>`
- **Error**: `SdkException<WnbaV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game10` | `Models/Game10.cs` |
| `WnbaV3ScoresSchedulesError` | `Errors/WnbaV3ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresSchedulesBasic

- **Signature**: `WnbaV3ScoresSchedulesBasic(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<SchedulesBasic>`
- **Error**: `SdkException<WnbaV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `SchedulesBasic` | `Models/SchedulesBasic.cs` |
| `WnbaV3ScoresSchedulesBasicError` | `Errors/WnbaV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresSeasonCurrent

- **Signature**: `WnbaV3ScoresSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Season7`
- **Error**: `SdkException<WnbaV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Season7` | `Models/Season7.cs` |
| `WnbaV3ScoresSeasonCurrentError` | `Errors/WnbaV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresSportsbooksByActive

- **Signature**: `WnbaV3ScoresSportsbooksByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<WnbaV3ScoresSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `WnbaV3ScoresSportsbooksByActiveError` | `Errors/WnbaV3ScoresSportsbooksByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresStadiums

- **Signature**: `WnbaV3ScoresStadiums(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Stadium6>`
- **Error**: `SdkException<WnbaV3ScoresStadiumsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Stadium6` | `Models/Stadium6.cs` |
| `WnbaV3ScoresStadiumsError` | `Errors/WnbaV3ScoresStadiumsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresStandings

- **Signature**: `WnbaV3ScoresStandings(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `void` (Task)
- **Error**: `SdkException<WnbaV3ScoresStandingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `WnbaV3ScoresStandingsError` | `Errors/WnbaV3ScoresStandingsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresTeamGameStatsByDateFinal

- **Signature**: `WnbaV3ScoresTeamGameStatsByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame7>`
- **Error**: `SdkException<WnbaV3ScoresTeamGameStatsByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame7` | `Models/TeamGame7.cs` |
| `WnbaV3ScoresTeamGameStatsByDateFinalError` | `Errors/WnbaV3ScoresTeamGameStatsByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresTeamGameStatsByDateLiveFinal

- **Signature**: `WnbaV3ScoresTeamGameStatsByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamGame7>`
- **Error**: `SdkException<WnbaV3ScoresTeamGameStatsByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamGame7` | `Models/TeamGame7.cs` |
| `WnbaV3ScoresTeamGameStatsByDateLiveFinalError` | `Errors/WnbaV3ScoresTeamGameStatsByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresTeamProfilesAll

- **Signature**: `WnbaV3ScoresTeamProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team8>`
- **Error**: `SdkException<WnbaV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team8` | `Models/Team8.cs` |
| `WnbaV3ScoresTeamProfilesAllError` | `Errors/WnbaV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### WnbaV3ScoresTeamSeasonStats

- **Signature**: `WnbaV3ScoresTeamSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TeamSeason7>`
- **Error**: `SdkException<WnbaV3ScoresTeamSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamSeason7` | `Models/TeamSeason7.cs` |
| `WnbaV3ScoresTeamSeasonStatsError` | `Errors/WnbaV3ScoresTeamSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

