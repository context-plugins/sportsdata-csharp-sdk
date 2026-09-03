<!-- Generated file — do not edit; regenerated with the SDK. -->

# MmaV3Scores — operations

Accessor: `client.MmaV3Scores` · Source: `Api/MmaV3Scores.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MmaV3ScoresEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresEvent(Format format, string eventid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `EventDetail`
- **Error**: `SdkException<MmaV3ScoresEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `EventDetail` | `Models/EventDetail.cs` |
| `MmaV3ScoresEventError` | `Errors/MmaV3ScoresEventError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3ScoresFighterProfileByFighter

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresFighterProfileByFighter(Format format, string fighterid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Fighter`
- **Error**: `SdkException<MmaV3ScoresFighterProfileByFighterError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Fighter` | `Models/Fighter.cs` |
| `MmaV3ScoresFighterProfileByFighterError` | `Errors/MmaV3ScoresFighterProfileByFighterError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3ScoresFighterProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresFighterProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Fighter>`
- **Error**: `SdkException<MmaV3ScoresFighterProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Fighter` | `Models/Fighter.cs` |
| `MmaV3ScoresFighterProfilesAllError` | `Errors/MmaV3ScoresFighterProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3ScoresFighterProfilesBasicAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresFighterProfilesBasicAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<FighterBasic>`
- **Error**: `SdkException<MmaV3ScoresFighterProfilesBasicAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FighterBasic` | `Models/FighterBasic.cs` |
| `MmaV3ScoresFighterProfilesBasicAllError` | `Errors/MmaV3ScoresFighterProfilesBasicAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3ScoresLeagues

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresLeagues(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<League>`
- **Error**: `SdkException<MmaV3ScoresLeaguesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `League` | `Models/League.cs` |
| `MmaV3ScoresLeaguesError` | `Errors/MmaV3ScoresLeaguesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresSchedules(Format format, string league, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Event>`
- **Error**: `SdkException<MmaV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Event` | `Models/Event.cs` |
| `MmaV3ScoresSchedulesError` | `Errors/MmaV3ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

