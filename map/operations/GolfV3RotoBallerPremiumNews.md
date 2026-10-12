<!-- Generated file — do not edit; regenerated with the SDK. -->

# GolfV3RotoBallerPremiumNews — operations

Accessor: `client.GolfV3RotoBallerPremiumNews` · Source: `src/SportsDataIo/Api/GolfV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GolfV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3NewsRotoballerPremiumNews(GolfV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<News2>`
- **Error**: `ApiException<GolfV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3NewsRotoballerPremiumNewsRequest` | `src/SportsDataIo/Requests/GolfV3RotoBallerPremiumNews/GolfV3NewsRotoballerPremiumNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News2` | `src/SportsDataIo/Models/News2.cs` |
| `GolfV3NewsRotoballerPremiumNewsError` | `src/SportsDataIo/Errors/GolfV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3NewsRotoballerPremiumNewsByDate(GolfV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<News2>`
- **Error**: `ApiException<GolfV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV3NewsRotoballerPremiumNewsByDateRequest` | `src/SportsDataIo/Requests/GolfV3RotoBallerPremiumNews/GolfV3NewsRotoballerPremiumNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News2` | `src/SportsDataIo/Models/News2.cs` |
| `GolfV3NewsRotoballerPremiumNewsByDateError` | `src/SportsDataIo/Errors/GolfV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

