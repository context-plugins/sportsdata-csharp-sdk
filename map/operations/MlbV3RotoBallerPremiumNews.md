<!-- Generated file — do not edit; regenerated with the SDK. -->

# MlbV3RotoBallerPremiumNews — operations

Accessor: `client.MlbV3RotoBallerPremiumNews` · Source: `Api/MlbV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MlbV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3NewsRotoballerPremiumNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News>`
- **Error**: `SdkException<MlbV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News` | `Models/News.cs` |
| `MlbV3NewsRotoballerPremiumNewsError` | `Errors/MlbV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### MlbV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MlbV3NewsRotoballerPremiumNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News>`
- **Error**: `SdkException<MlbV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News` | `Models/News.cs` |
| `MlbV3NewsRotoballerPremiumNewsByDateError` | `Errors/MlbV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

