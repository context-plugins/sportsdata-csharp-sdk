<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3RotoBallerPremiumNews — operations

Accessor: `client.NflV3RotoBallerPremiumNews` · Source: `Api/NflV3RotoBallerPremiumNews.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3NewsRotoballerPremiumNews

- **Signature**: `NflV3NewsRotoballerPremiumNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NflV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NflV3NewsRotoballerPremiumNewsError` | `Errors/NflV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3NewsRotoballerPremiumNewsByDate

- **Signature**: `NflV3NewsRotoballerPremiumNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NflV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NflV3NewsRotoballerPremiumNewsByDateError` | `Errors/NflV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NflV3NewsRotoballerPremiumNewsByTeam

- **Signature**: `NflV3NewsRotoballerPremiumNewsByTeam(Format format, string team, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News1>`
- **Error**: `SdkException<NflV3NewsRotoballerPremiumNewsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News1` | `Models/News1.cs` |
| `NflV3NewsRotoballerPremiumNewsByTeamError` | `Errors/NflV3NewsRotoballerPremiumNewsByTeamError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

