<!-- Generated file — do not edit; regenerated with the SDK. -->

# GolfV3RotoBallerPremiumNews — operations

Accessor: `client.GolfV3RotoBallerPremiumNews` · Source: `Api/GolfV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GolfV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3NewsRotoballerPremiumNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News2>`
- **Error**: `SdkException<GolfV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News2` | `Models/News2.cs` |
| `GolfV3NewsRotoballerPremiumNewsError` | `Errors/GolfV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV3NewsRotoballerPremiumNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News2>`
- **Error**: `SdkException<GolfV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News2` | `Models/News2.cs` |
| `GolfV3NewsRotoballerPremiumNewsByDateError` | `Errors/GolfV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

