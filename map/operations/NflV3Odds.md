<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3Odds — operations

Accessor: `client.NflV3Odds` · Source: `Api/NflV3Odds.cs` · 34 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3OddsBettingEventsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingEventsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Error**: `SdkException<NflV3OddsBettingEventsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent` | `Models/BettingEvent.cs` |
| `NflV3OddsBettingEventsByDateError` | `Errors/NflV3OddsBettingEventsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingEventsBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingEventsBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Error**: `SdkException<NflV3OddsBettingEventsBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent` | `Models/BettingEvent.cs` |
| `NflV3OddsBettingEventsBySeasonError` | `Errors/NflV3OddsBettingEventsBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingFuturesBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingFuturesBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Error**: `SdkException<NflV3OddsBettingFuturesBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent` | `Models/BettingEvent.cs` |
| `NflV3OddsBettingFuturesBySeasonError` | `Errors/NflV3OddsBettingFuturesBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingFuturesBySeasonSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingFuturesBySeasonSportsbookGroup(Format format, string season, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<BettingEvent>`
- **Error**: `SdkException<NflV3OddsBettingFuturesBySeasonSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEvent` | `Models/BettingEvent.cs` |
| `NflV3OddsBettingFuturesBySeasonSportsbookGroupError` | `Errors/NflV3OddsBettingFuturesBySeasonSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<NflV3OddsBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketError` | `Errors/NflV3OddsBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketSportsbookGroup(Format format, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarket`
- **Error**: `SdkException<NflV3OddsBettingMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketSportsbookGroupError` | `Errors/NflV3OddsBettingMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByEvent(Format format, string eventId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<NflV3OddsBettingMarketsByEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByEventError` | `Errors/NflV3OddsBettingMarketsByEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByEventSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByEventSportsbookGroup(Format format, string eventId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<NflV3OddsBettingMarketsByEventSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByEventSportsbookGroupError` | `Errors/NflV3OddsBettingMarketsByEventSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByGame(Format format, string scoreid, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<NflV3OddsBettingMarketsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByGameError` | `Errors/NflV3OddsBettingMarketsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByGameSportsbookGroup(Format format, string gameid, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<NflV3OddsBettingMarketsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByGameSportsbookGroupError` | `Errors/NflV3OddsBettingMarketsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByMarketType

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByMarketType(Format format, string eventId, string marketTypeId, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<NflV3OddsBettingMarketsByMarketTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByMarketTypeError` | `Errors/NflV3OddsBettingMarketsByMarketTypeError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMarketsByMarketTypeSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMarketsByMarketTypeSportsbookGroup(Format format, string eventId, string marketTypeId, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError` | `Errors/NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingMetadata

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingMetadata(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingEntityMetadataCollection`
- **Error**: `SdkException<NflV3OddsBettingMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingEntityMetadataCollection` | `Models/BettingEntityMetadataCollection.cs` |
| `NflV3OddsBettingMetadataError` | `Errors/NflV3OddsBettingMetadataError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingPlayerPropsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingPlayerPropsByGame(Format format, string scoreid, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<NflV3OddsBettingPlayerPropsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingPlayerPropsByGameError` | `Errors/NflV3OddsBettingPlayerPropsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingPlayerPropsByGameSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingPlayerPropsByGameSportsbookGroup(Format format, string scoreid, string sportsbookgroup, Include? include, RequestOptions? requestOptions = null, CancellationToken ct = default)`
  - `include` — nullable, no default → **must pass explicitly**
- **Query params (wire ← C#)**: `include` ← `include`
- **Returns**: `IReadOnlyList<BettingMarket>`
- **Error**: `SdkException<NflV3OddsBettingPlayerPropsByGameSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Include` | `Models/Enums/Include.cs` |
| `BettingMarket` | `Models/BettingMarket.cs` |
| `NflV3OddsBettingPlayerPropsByGameSportsbookGroupError` | `Errors/NflV3OddsBettingPlayerPropsByGameSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingResultsByMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingResultsByMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketResult`
- **Error**: `SdkException<NflV3OddsBettingResultsByMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketResult` | `Models/BettingMarketResult.cs` |
| `NflV3OddsBettingResultsByMarketError` | `Errors/NflV3OddsBettingResultsByMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingResultsByMarketSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingResultsByMarketSportsbookGroup(Format format, string marketId, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketResult`
- **Error**: `SdkException<NflV3OddsBettingResultsByMarketSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketResult` | `Models/BettingMarketResult.cs` |
| `NflV3OddsBettingResultsByMarketSportsbookGroupError` | `Errors/NflV3OddsBettingResultsByMarketSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingSplitsByBettingMarket

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingSplitsByBettingMarket(Format format, string marketId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `BettingMarketSplit`
- **Error**: `SdkException<NflV3OddsBettingSplitsByBettingMarketError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `BettingMarketSplit` | `Models/BettingMarketSplit.cs` |
| `NflV3OddsBettingSplitsByBettingMarketError` | `Errors/NflV3OddsBettingSplitsByBettingMarketError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingSplitsByGame

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingSplitsByGame(Format format, string scoreId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `GameBettingSplit`
- **Error**: `SdkException<NflV3OddsBettingSplitsByGameError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameBettingSplit` | `Models/GameBettingSplit.cs` |
| `NflV3OddsBettingSplitsByGameError` | `Errors/NflV3OddsBettingSplitsByGameError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingTrendsByMatchup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingTrendsByMatchup(Format format, string team, string opponent, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `MatchupTrends`
- **Error**: `SdkException<NflV3OddsBettingTrendsByMatchupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `MatchupTrends` | `Models/MatchupTrends.cs` |
| `NflV3OddsBettingTrendsByMatchupError` | `Errors/NflV3OddsBettingTrendsByMatchupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsBettingTrendsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsBettingTrendsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `TeamTrends`
- **Error**: `SdkException<NflV3OddsBettingTrendsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TeamTrends` | `Models/TeamTrends.cs` |
| `NflV3OddsBettingTrendsByTeamError` | `Errors/NflV3OddsBettingTrendsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsInGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsInGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsInGameOddsByWeekError` | `Errors/NflV3OddsInGameOddsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsInGameOddsByWeekSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsByWeekSportsbookGroup(Format format, string season, string week, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsInGameOddsByWeekSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsInGameOddsByWeekSportsbookGroupError` | `Errors/NflV3OddsInGameOddsByWeekSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsInGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsLineMovement(Format format, string scoreid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsInGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsInGameOddsLineMovementError` | `Errors/NflV3OddsInGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsInGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsLineMovementSportsbookGroup(Format format, string scoreid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsInGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsInGameOddsLineMovementSportsbookGroupError` | `Errors/NflV3OddsInGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(Format format, string scoreid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult>`
- **Error**: `SdkException<NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult` | `Models/GameInfoResult.cs` |
| `NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsPeriodGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPeriodGameOddsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsPeriodGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsPeriodGameOddsByWeekError` | `Errors/NflV3OddsPeriodGameOddsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsPeriodGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPeriodGameOddsLineMovement(Format format, string scoreid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsPeriodGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsPeriodGameOddsLineMovementError` | `Errors/NflV3OddsPeriodGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup(Format format, string season, string week, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError` | `Errors/NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(Format format, string scoreid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError` | `Errors/NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(Format format, string scoreid, string sportsbookgroup, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfoResult>`
- **Error**: `SdkException<NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfoResult` | `Models/GameInfoResult.cs` |
| `NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError` | `Errors/NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsPreGameOddsByWeek

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameOddsByWeek(Format format, string season, string week, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsPreGameOddsByWeekError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsPreGameOddsByWeekError` | `Errors/NflV3OddsPreGameOddsByWeekError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsPreGameOddsLineMovement

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsPreGameOddsLineMovement(Format format, string scoreid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<GameInfo>`
- **Error**: `SdkException<NflV3OddsPreGameOddsLineMovementError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `GameInfo` | `Models/GameInfo.cs` |
| `NflV3OddsPreGameOddsLineMovementError` | `Errors/NflV3OddsPreGameOddsLineMovementError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3OddsSportsbooksActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3OddsSportsbooksActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Sportsbook>`
- **Error**: `SdkException<NflV3OddsSportsbooksActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Sportsbook` | `Models/Sportsbook.cs` |
| `NflV3OddsSportsbooksActiveError` | `Errors/NflV3OddsSportsbooksActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

