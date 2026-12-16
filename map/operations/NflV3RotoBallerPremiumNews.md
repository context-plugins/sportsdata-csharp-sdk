<!-- Generated file — do not edit; regenerated with the SDK. -->

# NflV3RotoBallerPremiumNews — operations

Accessor: `client.NflV3RotoBallerPremiumNews` · Source: `src/SportsDataIo/Api/NflV3RotoBallerPremiumNews.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NflV3NewsRotoballerPremiumNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3NewsRotoballerPremiumNews(NflV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<News>`
- **Result**: `Task<ApiResult<IReadOnlyList<News>, NflV3NewsRotoballerPremiumNewsError>> NflV3NewsRotoballerPremiumNewsAsResult(NflV3NewsRotoballerPremiumNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3NewsRotoballerPremiumNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3NewsRotoballerPremiumNewsRequest` | `src/SportsDataIo/Requests/NflV3RotoBallerPremiumNews/NflV3NewsRotoballerPremiumNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News` | `src/SportsDataIo/Models/News.cs` |
| `NflV3NewsRotoballerPremiumNewsError` | `src/SportsDataIo/Errors/NflV3NewsRotoballerPremiumNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3NewsRotoballerPremiumNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3NewsRotoballerPremiumNewsByDate(NflV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<News>`
- **Result**: `Task<ApiResult<IReadOnlyList<News>, NflV3NewsRotoballerPremiumNewsByDateError>> NflV3NewsRotoballerPremiumNewsByDateAsResult(NflV3NewsRotoballerPremiumNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3NewsRotoballerPremiumNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3NewsRotoballerPremiumNewsByDateRequest` | `src/SportsDataIo/Requests/NflV3RotoBallerPremiumNews/NflV3NewsRotoballerPremiumNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News` | `src/SportsDataIo/Models/News.cs` |
| `NflV3NewsRotoballerPremiumNewsByDateError` | `src/SportsDataIo/Errors/NflV3NewsRotoballerPremiumNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NflV3NewsRotoballerPremiumNewsByTeam

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NflV3NewsRotoballerPremiumNewsByTeam(NflV3NewsRotoballerPremiumNewsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Team`
- **Returns**: `IReadOnlyList<News>`
- **Result**: `Task<ApiResult<IReadOnlyList<News>, NflV3NewsRotoballerPremiumNewsByTeamError>> NflV3NewsRotoballerPremiumNewsByTeamAsResult(NflV3NewsRotoballerPremiumNewsByTeamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NflV3NewsRotoballerPremiumNewsByTeamError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NflV3NewsRotoballerPremiumNewsByTeamRequest` | `src/SportsDataIo/Requests/NflV3RotoBallerPremiumNews/NflV3NewsRotoballerPremiumNewsByTeamRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `News` | `src/SportsDataIo/Models/News.cs` |
| `NflV3NewsRotoballerPremiumNewsByTeamError` | `src/SportsDataIo/Errors/NflV3NewsRotoballerPremiumNewsByTeamError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

