<!-- Generated file — do not edit; regenerated with the SDK. -->

# NhlV3RotoBallerPremiumNews — operations

Accessor: `client.NhlV3RotoBallerPremiumNews` · Source: `Api/NhlV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NhlV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3NewsRotoballerPremiumNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NhlV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NhlV3NewsRotoballerPremiumNewsError` | `Errors/NhlV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NhlV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NhlV3NewsRotoballerPremiumNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NhlV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NhlV3NewsRotoballerPremiumNewsByDateError` | `Errors/NhlV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

