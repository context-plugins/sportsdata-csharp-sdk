<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3RotoBallerPremiumNews — operations

Accessor: `client.NbaV3RotoBallerPremiumNews` · Source: `src/SportsDataIo/Api/NbaV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3NewsRotoballerPremiumNews(NbaV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<NewsNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsNbaApi>, NbaV3NewsRotoballerPremiumNewsError>> NbaV3NewsRotoballerPremiumNewsAsResult(NbaV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3NewsRotoballerPremiumNewsRequest` | `src/SportsDataIo/Requests/NbaV3RotoBallerPremiumNews/NbaV3NewsRotoballerPremiumNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsNbaApi` | `src/SportsDataIo/Models/NewsNbaApi.cs` |
| `NbaV3NewsRotoballerPremiumNewsError` | `src/SportsDataIo/Errors/NbaV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NbaV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NbaV3NewsRotoballerPremiumNewsByDate(NbaV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<NewsNbaApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsNbaApi>, NbaV3NewsRotoballerPremiumNewsByDateError>> NbaV3NewsRotoballerPremiumNewsByDateAsResult(NbaV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NbaV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NbaV3NewsRotoballerPremiumNewsByDateRequest` | `src/SportsDataIo/Requests/NbaV3RotoBallerPremiumNews/NbaV3NewsRotoballerPremiumNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsNbaApi` | `src/SportsDataIo/Models/NewsNbaApi.cs` |
| `NbaV3NewsRotoballerPremiumNewsByDateError` | `src/SportsDataIo/Errors/NbaV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

