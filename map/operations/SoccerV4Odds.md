<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Odds — operations

Accessor: `client.SoccerV4Odds` · Source: `Api/SoccerV4Odds.cs` · 28 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingEventsByDate(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent3>`
- **Error**: `SdkException<SoccerV4OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent3` | `Models/BettingEvent3.cs` |
| `SoccerV4OddsBettingEventsByDateError` | `Errors/SoccerV4OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingEventsBySeason(Format format, string competition, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent3>`
- **Error**: `SdkException<SoccerV4OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent3` | `Models/BettingEvent3.cs` |
| `SoccerV4OddsBettingEventsBySeasonError` | `Errors/SoccerV4OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingFuturesBySeason(Format format, string competition, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent3>`
- **Error**: `SdkException<SoccerV4OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent3` | `Models/BettingEvent3.cs` |
| `SoccerV4OddsBettingFuturesBySeasonError` | `Errors/SoccerV4OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingFuturesBySeasonSportsbookGroup(Format format, string competition, string season, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent3>`
- **Error**: `SdkException<SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent3` | `Models/BettingEvent3.cs` |
| `SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError` | `Errors/SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarket(Format format, string competition, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket1`
- **Error**: `SdkException<SoccerV4OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingMarketError` | `Errors/SoccerV4OddsBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketSportsbookGroup(Format format, string competition, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket1`
- **Error**: `SdkException<SoccerV4OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingMarketSportsbookGroupError` | `Errors/SoccerV4OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByEvent(Format format, string competition, string eventId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<SoccerV4OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingMarketsByEventError` | `Errors/SoccerV4OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByEventSportsbookGroup(Format format, string competition, string eventId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<SoccerV4OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingMarketsByEventSportsbookGroupError` | `Errors/SoccerV4OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByGame(Format format, string competition, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<SoccerV4OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingMarketsByGameError` | `Errors/SoccerV4OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByGameSportsbookGroup(Format format, string competition, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<SoccerV4OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingMarketsByGameSportsbookGroupError` | `Errors/SoccerV4OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByMarketType(Format format, string competition, string eventId, string marketTypeId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<SoccerV4OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingMarketsByMarketTypeError` | `Errors/SoccerV4OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroup(Format format, string competition, string eventId, string marketTypeId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError` | `Errors/SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection1`
- **Error**: `SdkException<SoccerV4OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection1` | `Models/BettingEntityMetadataCollection1.cs` |
| `SoccerV4OddsBettingMetadataError` | `Errors/SoccerV4OddsBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingPlayerPropsByGame(Format format, string competition, string gameId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<SoccerV4OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingPlayerPropsByGameError` | `Errors/SoccerV4OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsBettingPlayerPropsByGameSportsbookGroup(Format format, string competition, string gameId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingMarket1>`
- **Error**: `SdkException<SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket1` | `Models/BettingMarket1.cs` |
| `SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError` | `Errors/SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsByDate(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsInGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsInGameOddsByDateError` | `Errors/SoccerV4OddsInGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsByDateSportsbookGroup(Format format, string competition, string date, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsInGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsInGameOddsByDateSportsbookGroupError` | `Errors/SoccerV4OddsInGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsLineMovement(Format format, string competition, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsInGameOddsLineMovementError` | `Errors/SoccerV4OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsLineMovementSportsbookGroup(Format format, string competition, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsInGameOddsLineMovementSportsbookGroupError` | `Errors/SoccerV4OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroup(Format format, string competition, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult6>`
- **Error**: `SdkException<SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult6` | `Models/GameInfoResult6.cs` |
| `SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/SoccerV4OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsPeriodGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPeriodGameOddsByDate(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsPeriodGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsPeriodGameOddsByDateError` | `Errors/SoccerV4OddsPeriodGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPeriodGameOddsLineMovement(Format format, string competition, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsPeriodGameOddsLineMovementError` | `Errors/SoccerV4OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(Format format, string competition, string date, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError` | `Errors/SoccerV4OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(Format format, string competition, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `Errors/SoccerV4OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(Format format, string competition, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult6>`
- **Error**: `SdkException<SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult6` | `Models/GameInfoResult6.cs` |
| `SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/SoccerV4OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameOddsByDate(Format format, string competition, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsPreGameOddsByDateError` | `Errors/SoccerV4OddsPreGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsPreGameOddsLineMovement(Format format, string competition, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo7>`
- **Error**: `SdkException<SoccerV4OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo7` | `Models/GameInfo7.cs` |
| `SoccerV4OddsPreGameOddsLineMovementError` | `Errors/SoccerV4OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### SoccerV4OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4OddsSportsbooksByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<SoccerV4OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `SoccerV4OddsSportsbooksByActiveError` | `Errors/SoccerV4OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

