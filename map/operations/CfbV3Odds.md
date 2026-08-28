<!-- Generated file — do not edit; regenerated with the SDK. -->

# CfbV3Odds — operations

Accessor: `client.CfbV3Odds` · Source: `Api/CfbV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CfbV3OddsBettingEventsByDate

- **Signature**: `CfbV3OddsBettingEventsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Error**: `SdkException<CfbV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent` | `Models/BettingEvent.cs` |
| `CfbV3OddsBettingEventsByDateError` | `Errors/CfbV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingEventsBySeason

- **Signature**: `CfbV3OddsBettingEventsBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Error**: `SdkException<CfbV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent` | `Models/BettingEvent.cs` |
| `CfbV3OddsBettingEventsBySeasonError` | `Errors/CfbV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingFuturesBySeason

- **Signature**: `CfbV3OddsBettingFuturesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Error**: `SdkException<CfbV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent` | `Models/BettingEvent.cs` |
| `CfbV3OddsBettingFuturesBySeasonError` | `Errors/CfbV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingFuturesBySeasonSportsbookGroup

- **Signature**: `CfbV3OddsBettingFuturesBySeasonSportsbookGroup(Format format, string season, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Error**: `SdkException<CfbV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent` | `Models/BettingEvent.cs` |
| `CfbV3OddsBettingFuturesBySeasonSportsbookGroupError` | `Errors/CfbV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMarket

- **Signature**: `CfbV3OddsBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<CfbV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingMarketError` | `Errors/CfbV3OddsBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketSportsbookGroup

- **Signature**: `CfbV3OddsBettingMarketSportsbookGroup(Format format, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<CfbV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingMarketSportsbookGroupError` | `Errors/CfbV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByEvent

- **Signature**: `CfbV3OddsBettingMarketsByEvent(Format format, string eventId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CfbV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingMarketsByEventError` | `Errors/CfbV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByEventSportsbookGroup

- **Signature**: `CfbV3OddsBettingMarketsByEventSportsbookGroup(Format format, string eventId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CfbV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingMarketsByEventSportsbookGroupError` | `Errors/CfbV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByGame

- **Signature**: `CfbV3OddsBettingMarketsByGame(Format format, string gameid, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CfbV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingMarketsByGameError` | `Errors/CfbV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByGameSportsbookGroup

- **Signature**: `CfbV3OddsBettingMarketsByGameSportsbookGroup(Format format, string gameid, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CfbV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingMarketsByGameSportsbookGroupError` | `Errors/CfbV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByMarketType

- **Signature**: `CfbV3OddsBettingMarketsByMarketType(Format format, string eventId, string marketTypeId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CfbV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingMarketsByMarketTypeError` | `Errors/CfbV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Signature**: `CfbV3OddsBettingMarketsByMarketTypeSportsbookGroup(Format format, string eventId, string marketTypeId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `Errors/CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingMetadata

- **Signature**: `CfbV3OddsBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection`
- **Error**: `SdkException<CfbV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection` | `Models/BettingEntityMetadataCollection.cs` |
| `CfbV3OddsBettingMetadataError` | `Errors/CfbV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingPlayerPropsByGame

- **Signature**: `CfbV3OddsBettingPlayerPropsByGame(Format format, string gameId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CfbV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingPlayerPropsByGameError` | `Errors/CfbV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Signature**: `CfbV3OddsBettingPlayerPropsByGameSportsbookGroup(Format format, string gameId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<CfbV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `CfbV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `Errors/CfbV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingResultsByMarket

- **Signature**: `CfbV3OddsBettingResultsByMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketResult`
- **Error**: `SdkException<CfbV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketResult` | `Models/BettingMarketResult.cs` |
| `CfbV3OddsBettingResultsByMarketError` | `Errors/CfbV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingResultsByMarketSportsbookGroup

- **Signature**: `CfbV3OddsBettingResultsByMarketSportsbookGroup(Format format, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketResult`
- **Error**: `SdkException<CfbV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketResult` | `Models/BettingMarketResult.cs` |
| `CfbV3OddsBettingResultsByMarketSportsbookGroupError` | `Errors/CfbV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingSplitsByBettingMarket

- **Signature**: `CfbV3OddsBettingSplitsByBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketSplit`
- **Error**: `SdkException<CfbV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketSplit` | `Models/BettingMarketSplit.cs` |
| `CfbV3OddsBettingSplitsByBettingMarketError` | `Errors/CfbV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingSplitsByGame

- **Signature**: `CfbV3OddsBettingSplitsByGame(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `GameBettingSplit1`
- **Error**: `SdkException<CfbV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameBettingSplit1` | `Models/GameBettingSplit1.cs` |
| `CfbV3OddsBettingSplitsByGameError` | `Errors/CfbV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingTrendsByMatchup

- **Signature**: `CfbV3OddsBettingTrendsByMatchup(Format format, string team, string opponent, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `MatchupTrends`
- **Error**: `SdkException<CfbV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `MatchupTrends` | `Models/MatchupTrends.cs` |
| `CfbV3OddsBettingTrendsByMatchupError` | `Errors/CfbV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsBettingTrendsByTeam

- **Signature**: `CfbV3OddsBettingTrendsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TeamTrends`
- **Error**: `SdkException<CfbV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamTrends` | `Models/TeamTrends.cs` |
| `CfbV3OddsBettingTrendsByTeamError` | `Errors/CfbV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsByWeek

- **Signature**: `CfbV3OddsInGameOddsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsInGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsInGameOddsByWeekError` | `Errors/CfbV3OddsInGameOddsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsByWeekSportsbookGroup

- **Signature**: `CfbV3OddsInGameOddsByWeekSportsbookGroup(Format format, string season, string week, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsInGameOddsByWeekSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsInGameOddsByWeekSportsbookGroupError` | `Errors/CfbV3OddsInGameOddsByWeekSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsLineMovement

- **Signature**: `CfbV3OddsInGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsInGameOddsLineMovementError` | `Errors/CfbV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsLineMovementSportsbookGroup

- **Signature**: `CfbV3OddsInGameOddsLineMovementSportsbookGroup(Format format, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsInGameOddsLineMovementSportsbookGroupError` | `Errors/CfbV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Signature**: `CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(Format format, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult1>`
- **Error**: `SdkException<CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult1` | `Models/GameInfoResult1.cs` |
| `CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsPeriodGameOddsByWeek

- **Signature**: `CfbV3OddsPeriodGameOddsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsPeriodGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsPeriodGameOddsByWeekError` | `Errors/CfbV3OddsPeriodGameOddsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsPeriodGameOddsLineMovement

- **Signature**: `CfbV3OddsPeriodGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsPeriodGameOddsLineMovementError` | `Errors/CfbV3OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup

- **Signature**: `CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup(Format format, string season, string week, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError` | `Errors/CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Signature**: `CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(Format format, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `Errors/CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Signature**: `CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(Format format, string gameid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult1>`
- **Error**: `SdkException<CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult1` | `Models/GameInfoResult1.cs` |
| `CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsPreGameOddsByWeek

- **Signature**: `CfbV3OddsPreGameOddsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsPreGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsPreGameOddsByWeekError` | `Errors/CfbV3OddsPreGameOddsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsPreGameOddsLineMovement

- **Signature**: `CfbV3OddsPreGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo1>`
- **Error**: `SdkException<CfbV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo1` | `Models/GameInfo1.cs` |
| `CfbV3OddsPreGameOddsLineMovementError` | `Errors/CfbV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CfbV3OddsSportsbooksByActive

- **Signature**: `CfbV3OddsSportsbooksByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<CfbV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `CfbV3OddsSportsbooksByActiveError` | `Errors/CfbV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

