<!-- Generated file — do not edit; regenerated with the SDK. -->

# MmaV3Stats — operations

Accessor: `client.MmaV3Stats` · Source: `Api/MmaV3Stats.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MmaV3StatsFightBasicFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3StatsFightBasicFinal(Format format, string fightid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `FightBasic`
- **Error**: `SdkException<MmaV3StatsFightBasicFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FightBasic` | `Models/FightBasic.cs` |
| `MmaV3StatsFightBasicFinalError` | `Errors/MmaV3StatsFightBasicFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3StatsFightBasicLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3StatsFightBasicLiveFinal(Format format, string fightid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `FightBasic`
- **Error**: `SdkException<MmaV3StatsFightBasicLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FightBasic` | `Models/FightBasic.cs` |
| `MmaV3StatsFightBasicLiveFinalError` | `Errors/MmaV3StatsFightBasicLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3StatsFightFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3StatsFightFinal(Format format, string fightid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `FightDetail`
- **Error**: `SdkException<MmaV3StatsFightFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FightDetail` | `Models/FightDetail.cs` |
| `MmaV3StatsFightFinalError` | `Errors/MmaV3StatsFightFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MmaV3StatsFightLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3StatsFightLiveFinal(Format format, string fightid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `FightDetail`
- **Error**: `SdkException<MmaV3StatsFightLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FightDetail` | `Models/FightDetail.cs` |
| `MmaV3StatsFightLiveFinalError` | `Errors/MmaV3StatsFightLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

