<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3Odds — operations

Accessor: `client.MlbV3Odds` · Source: `Api/MlbV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingEventsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent1>`
- **Error**: `SdkException<MlbV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent1` | `Models/BettingEvent1.cs` |
| `MlbV3OddsBettingEventsByDateError` | `Errors/MlbV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingEventsBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent1>`
- **Error**: `SdkException<MlbV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent1` | `Models/BettingEvent1.cs` |
| `MlbV3OddsBettingEventsBySeasonError` | `Errors/MlbV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingFuturesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent1>`
- **Error**: `SdkException<MlbV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent1` | `Models/BettingEvent1.cs` |
| `MlbV3OddsBettingFuturesBySeasonError` | `Errors/MlbV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingFuturesBySeasonSportsbookGroup(Format format, string season, string sportsbookGroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent1>`
- **Error**: `SdkException<MlbV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent1` | `Models/BettingEvent1.cs` |
| `MlbV3OddsBettingFuturesBySeasonSportsbookGroupError` | `Errors/MlbV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<MlbV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingMarketError` | `Errors/MlbV3OddsBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketSportsbookGroup(Format format, string marketId, string sportsbookGroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<MlbV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingMarketSportsbookGroupError` | `Errors/MlbV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByEvent(Format format, string eventId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<MlbV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingMarketsByEventError` | `Errors/MlbV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByEventSportsbookGroup(Format format, string eventId, string sportsbookGroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<MlbV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingMarketsByEventSportsbookGroupError` | `Errors/MlbV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByGame(Format format, string gameId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<MlbV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingMarketsByGameError` | `Errors/MlbV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByGameSportsbookGroup(Format format, string gameId, string sportsbookGroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<MlbV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingMarketsByGameSportsbookGroupError` | `Errors/MlbV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByMarketType(Format format, string eventId, string marketTypeId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<MlbV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingMarketsByMarketTypeError` | `Errors/MlbV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMarketsByMarketTypeSportsbookGroup(Format format, string eventId, string marketTypeId, string sportsbookGroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `Errors/MlbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection`
- **Error**: `SdkException<MlbV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection` | `Models/BettingEntityMetadataCollection.cs` |
| `MlbV3OddsBettingMetadataError` | `Errors/MlbV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingPlayerPropsByGame(Format format, string gameId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<MlbV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingPlayerPropsByGameError` | `Errors/MlbV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingPlayerPropsByGameSportsbookGroup(Format format, string gameId, string sportsbookGroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<MlbV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `MlbV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `Errors/MlbV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingResultsByMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketResult`
- **Error**: `SdkException<MlbV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketResult` | `Models/BettingMarketResult.cs` |
| `MlbV3OddsBettingResultsByMarketError` | `Errors/MlbV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingResultsByMarketSportsbookGroup(Format format, string marketId, string sportsbookGroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketResult`
- **Error**: `SdkException<MlbV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketResult` | `Models/BettingMarketResult.cs` |
| `MlbV3OddsBettingResultsByMarketSportsbookGroupError` | `Errors/MlbV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingSplitsByBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketSplit`
- **Error**: `SdkException<MlbV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketSplit` | `Models/BettingMarketSplit.cs` |
| `MlbV3OddsBettingSplitsByBettingMarketError` | `Errors/MlbV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingSplitsByGame(Format format, string gameId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `GameBettingSplit1`
- **Error**: `SdkException<MlbV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameBettingSplit1` | `Models/GameBettingSplit1.cs` |
| `MlbV3OddsBettingSplitsByGameError` | `Errors/MlbV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingTrendsByMatchup(Format format, string team, string opponent, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `MatchupTrends2`
- **Error**: `SdkException<MlbV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `MatchupTrends2` | `Models/MatchupTrends2.cs` |
| `MlbV3OddsBettingTrendsByMatchupError` | `Errors/MlbV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsBettingTrendsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TeamTrends1`
- **Error**: `SdkException<MlbV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamTrends1` | `Models/TeamTrends1.cs` |
| `MlbV3OddsBettingTrendsByTeamError` | `Errors/MlbV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsInGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsInGameOddsByDateError` | `Errors/MlbV3OddsInGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsByDateSportsbookGroup(Format format, string date, string sportsbookGroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsInGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsInGameOddsByDateSportsbookGroupError` | `Errors/MlbV3OddsInGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsInGameOddsLineMovementError` | `Errors/MlbV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsLineMovementSportsbookGroup(Format format, string gameid, string sportsbookGroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsInGameOddsLineMovementSportsbookGroupError` | `Errors/MlbV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(Format format, string gameid, string sportsbookGroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult2>`
- **Error**: `SdkException<MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult2` | `Models/GameInfoResult2.cs` |
| `MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/MlbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsPeriodGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPeriodGameOddsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsPeriodGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsPeriodGameOddsByDateError` | `Errors/MlbV3OddsPeriodGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPeriodGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsPeriodGameOddsLineMovementError` | `Errors/MlbV3OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(Format format, string date, string sportsbookGroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError` | `Errors/MlbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(Format format, string gameid, string sportsbookGroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `Errors/MlbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(Format format, string gameid, string sportsbookGroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult2>`
- **Error**: `SdkException<MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult2` | `Models/GameInfoResult2.cs` |
| `MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/MlbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsPreGameOddsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameOddsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsPreGameOddsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsPreGameOddsByDateError` | `Errors/MlbV3OddsPreGameOddsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsPreGameOddsLineMovement(Format format, string gameid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo2>`
- **Error**: `SdkException<MlbV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo2` | `Models/GameInfo2.cs` |
| `MlbV3OddsPreGameOddsLineMovementError` | `Errors/MlbV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3OddsSportsbooksByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3OddsSportsbooksByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<MlbV3OddsSportsbooksByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `MlbV3OddsSportsbooksByActiveError` | `Errors/MlbV3OddsSportsbooksByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

