<!-- Generated file — do not edit; regenerated with the SDK. -->

# NbaV3RotoBallerPremiumNews — operations

Accessor: `client.NbaV3RotoBallerPremiumNews` · Source: `Api/NbaV3RotoBallerPremiumNews.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NbaV3NewsRotoballerPremiumNews

- **Signature**: `NbaV3NewsRotoballerPremiumNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NbaV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NbaV3NewsRotoballerPremiumNewsError` | `Errors/NbaV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NbaV3NewsRotoballerPremiumNewsByDate

- **Signature**: `NbaV3NewsRotoballerPremiumNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NbaV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NbaV3NewsRotoballerPremiumNewsByDateError` | `Errors/NbaV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

