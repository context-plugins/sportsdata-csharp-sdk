<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3RotoBallerPremiumNews — operations

Accessor: `client.MlbV3RotoBallerPremiumNews` · Source: `src/SportsDataIo/Api/MlbV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3NewsRotoballerPremiumNews(MlbV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<NewsMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsMlbApi>, MlbV3NewsRotoballerPremiumNewsError>> MlbV3NewsRotoballerPremiumNewsAsResult(MlbV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3NewsRotoballerPremiumNewsRequest` | `src/SportsDataIo/Requests/MlbV3RotoBallerPremiumNews/MlbV3NewsRotoballerPremiumNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsMlbApi` | `src/SportsDataIo/Models/NewsMlbApi.cs` |
| `MlbV3NewsRotoballerPremiumNewsError` | `src/SportsDataIo/Errors/MlbV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MlbV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3NewsRotoballerPremiumNewsByDate(MlbV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<NewsMlbApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsMlbApi>, MlbV3NewsRotoballerPremiumNewsByDateError>> MlbV3NewsRotoballerPremiumNewsByDateAsResult(MlbV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MlbV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MlbV3NewsRotoballerPremiumNewsByDateRequest` | `src/SportsDataIo/Requests/MlbV3RotoBallerPremiumNews/MlbV3NewsRotoballerPremiumNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsMlbApi` | `src/SportsDataIo/Models/NewsMlbApi.cs` |
| `MlbV3NewsRotoballerPremiumNewsByDateError` | `src/SportsDataIo/Errors/MlbV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

