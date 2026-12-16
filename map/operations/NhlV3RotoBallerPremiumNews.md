<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3RotoBallerPremiumNews — operations

Accessor: `client.NhlV3RotoBallerPremiumNews` · Source: `src/SportsDataIo/Api/NhlV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3NewsRotoballerPremiumNews(NhlV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<NewsNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsNhlApi>, NhlV3NewsRotoballerPremiumNewsError>> NhlV3NewsRotoballerPremiumNewsAsResult(NhlV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3NewsRotoballerPremiumNewsRequest` | `src/SportsDataIo/Requests/NhlV3RotoBallerPremiumNews/NhlV3NewsRotoballerPremiumNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsNhlApi` | `src/SportsDataIo/Models/NewsNhlApi.cs` |
| `NhlV3NewsRotoballerPremiumNewsError` | `src/SportsDataIo/Errors/NhlV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NhlV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3NewsRotoballerPremiumNewsByDate(NhlV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<NewsNhlApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsNhlApi>, NhlV3NewsRotoballerPremiumNewsByDateError>> NhlV3NewsRotoballerPremiumNewsByDateAsResult(NhlV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NhlV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NhlV3NewsRotoballerPremiumNewsByDateRequest` | `src/SportsDataIo/Requests/NhlV3RotoBallerPremiumNews/NhlV3NewsRotoballerPremiumNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsNhlApi` | `src/SportsDataIo/Models/NewsNhlApi.cs` |
| `NhlV3NewsRotoballerPremiumNewsByDateError` | `src/SportsDataIo/Errors/NhlV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

