<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3Projections — operations

Accessor: `client.NhlV3Projections` · Source: `src/SportsDataIo/Api/NhlV3Projections.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3ProjectionsDfsSlatesByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ProjectionsDfsSlatesByDate(NhlV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<DfsSlateNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateNhlApi>, NhlV3ProjectionsDfsSlatesByDateError>> NhlV3ProjectionsDfsSlatesByDateAsResult(NhlV3ProjectionsDfsSlatesByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ProjectionsDfsSlatesByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ProjectionsDfsSlatesByDateRequest` | `src/SportsDataIo/Requests/NhlV3Projections/NhlV3ProjectionsDfsSlatesByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateNhlApi` | `src/SportsDataIo/Models/DfsSlateNhlApi.cs` |
| `NhlV3ProjectionsDfsSlatesByDateError` | `src/SportsDataIo/Errors/NhlV3ProjectionsDfsSlatesByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ProjectionsPlayerDetailsByInjured

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ProjectionsPlayerDetailsByInjured(NhlV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerNhlApi>, NhlV3ProjectionsPlayerDetailsByInjuredError>> NhlV3ProjectionsPlayerDetailsByInjuredAsResult(NhlV3ProjectionsPlayerDetailsByInjuredRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ProjectionsPlayerDetailsByInjuredError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ProjectionsPlayerDetailsByInjuredRequest` | `src/SportsDataIo/Requests/NhlV3Projections/NhlV3ProjectionsPlayerDetailsByInjuredRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerNhlApi` | `src/SportsDataIo/Models/PlayerNhlApi.cs` |
| `NhlV3ProjectionsPlayerDetailsByInjuredError` | `src/SportsDataIo/Errors/NhlV3ProjectionsPlayerDetailsByInjuredError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ProjectionsProjectedPlayerGameStatsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ProjectionsProjectedPlayerGameStatsByDate(NhlV3ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<PlayerGameProjectionNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGameProjectionNhlApi>, NhlV3ProjectionsProjectedPlayerGameStatsByDateError>> NhlV3ProjectionsProjectedPlayerGameStatsByDateAsResult(NhlV3ProjectionsProjectedPlayerGameStatsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ProjectionsProjectedPlayerGameStatsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ProjectionsProjectedPlayerGameStatsByDateRequest` | `src/SportsDataIo/Requests/NhlV3Projections/NhlV3ProjectionsProjectedPlayerGameStatsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGameProjectionNhlApi` | `src/SportsDataIo/Models/PlayerGameProjectionNhlApi.cs` |
| `NhlV3ProjectionsProjectedPlayerGameStatsByDateError` | `src/SportsDataIo/Errors/NhlV3ProjectionsProjectedPlayerGameStatsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3ProjectionsStartingGoaltendersByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3ProjectionsStartingGoaltendersByDate(NhlV3ProjectionsStartingGoaltendersByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<StartingGoaltenders>`
- **Result**: `Task<ApiResult<IReadOnlyList<StartingGoaltenders>, NhlV3ProjectionsStartingGoaltendersByDateError>> NhlV3ProjectionsStartingGoaltendersByDateAsResult(NhlV3ProjectionsStartingGoaltendersByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3ProjectionsStartingGoaltendersByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3ProjectionsStartingGoaltendersByDateRequest` | `src/SportsDataIo/Requests/NhlV3Projections/NhlV3ProjectionsStartingGoaltendersByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `StartingGoaltenders` | `src/SportsDataIo/Models/StartingGoaltenders.cs` |
| `NhlV3ProjectionsStartingGoaltendersByDateError` | `src/SportsDataIo/Errors/NhlV3ProjectionsStartingGoaltendersByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

