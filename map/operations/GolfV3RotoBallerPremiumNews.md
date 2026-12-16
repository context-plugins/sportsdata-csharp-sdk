<!-- Generated file — do not edit; regenerated with the SDK. -->

# GolfV3RotoBallerPremiumNews — operations

Accessor: `client.GolfV3RotoBallerPremiumNews` · Source: `src/SportsDataIo/Api/GolfV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GolfV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3NewsRotoballerPremiumNews(GolfV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<NewsGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsGolfApi>, GolfV3NewsRotoballerPremiumNewsError>> GolfV3NewsRotoballerPremiumNewsAsResult(GolfV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3NewsRotoballerPremiumNewsRequest` | `src/SportsDataIo/Requests/GolfV3RotoBallerPremiumNews/GolfV3NewsRotoballerPremiumNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsGolfApi` | `src/SportsDataIo/Models/NewsGolfApi.cs` |
| `GolfV3NewsRotoballerPremiumNewsError` | `src/SportsDataIo/Errors/GolfV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3NewsRotoballerPremiumNewsByDate(GolfV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<NewsGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsGolfApi>, GolfV3NewsRotoballerPremiumNewsByDateError>> GolfV3NewsRotoballerPremiumNewsByDateAsResult(GolfV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3NewsRotoballerPremiumNewsByDateRequest` | `src/SportsDataIo/Requests/GolfV3RotoBallerPremiumNews/GolfV3NewsRotoballerPremiumNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsGolfApi` | `src/SportsDataIo/Models/NewsGolfApi.cs` |
| `GolfV3NewsRotoballerPremiumNewsByDateError` | `src/SportsDataIo/Errors/GolfV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

