<!-- Generated file — do not edit; regenerated with the SDK. -->

# MmaV3Stats — operations

Accessor: `client.MmaV3Stats` · Source: `src/SportsDataIo/Api/MmaV3Stats.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MmaV3StatsFightBasicFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3StatsFightBasicFinal(MmaV3StatsFightBasicFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Fightid`
- **Returns**: `FightBasic`
- **Result**: `Task<ApiResult<FightBasic, MmaV3StatsFightBasicFinalError>> MmaV3StatsFightBasicFinalAsResult(MmaV3StatsFightBasicFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3StatsFightBasicFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3StatsFightBasicFinalRequest` | `src/SportsDataIo/Requests/MmaV3Stats/MmaV3StatsFightBasicFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FightBasic` | `src/SportsDataIo/Models/FightBasic.cs` |
| `MmaV3StatsFightBasicFinalError` | `src/SportsDataIo/Errors/MmaV3StatsFightBasicFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3StatsFightBasicLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3StatsFightBasicLiveFinal(MmaV3StatsFightBasicLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Fightid`
- **Returns**: `FightBasic`
- **Result**: `Task<ApiResult<FightBasic, MmaV3StatsFightBasicLiveFinalError>> MmaV3StatsFightBasicLiveFinalAsResult(MmaV3StatsFightBasicLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3StatsFightBasicLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3StatsFightBasicLiveFinalRequest` | `src/SportsDataIo/Requests/MmaV3Stats/MmaV3StatsFightBasicLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FightBasic` | `src/SportsDataIo/Models/FightBasic.cs` |
| `MmaV3StatsFightBasicLiveFinalError` | `src/SportsDataIo/Errors/MmaV3StatsFightBasicLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3StatsFightFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3StatsFightFinal(MmaV3StatsFightFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Fightid`
- **Returns**: `FightDetail`
- **Result**: `Task<ApiResult<FightDetail, MmaV3StatsFightFinalError>> MmaV3StatsFightFinalAsResult(MmaV3StatsFightFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3StatsFightFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3StatsFightFinalRequest` | `src/SportsDataIo/Requests/MmaV3Stats/MmaV3StatsFightFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FightDetail` | `src/SportsDataIo/Models/FightDetail.cs` |
| `MmaV3StatsFightFinalError` | `src/SportsDataIo/Errors/MmaV3StatsFightFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3StatsFightLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3StatsFightLiveFinal(MmaV3StatsFightLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Fightid`
- **Returns**: `FightDetail`
- **Result**: `Task<ApiResult<FightDetail, MmaV3StatsFightLiveFinalError>> MmaV3StatsFightLiveFinalAsResult(MmaV3StatsFightLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3StatsFightLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3StatsFightLiveFinalRequest` | `src/SportsDataIo/Requests/MmaV3Stats/MmaV3StatsFightLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FightDetail` | `src/SportsDataIo/Models/FightDetail.cs` |
| `MmaV3StatsFightLiveFinalError` | `src/SportsDataIo/Errors/MmaV3StatsFightLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

