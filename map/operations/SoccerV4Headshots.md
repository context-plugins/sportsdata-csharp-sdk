<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Headshots — operations

Accessor: `client.SoccerV4Headshots` · Source: `src/SportsDataIo/Api/SoccerV4Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4HeadshotsHeadshots(SoccerV4HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<HeadshotSoccerApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<HeadshotSoccerApi>, SoccerV4HeadshotsHeadshotsError>> SoccerV4HeadshotsHeadshotsAsResult(SoccerV4HeadshotsHeadshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SoccerV4HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SoccerV4HeadshotsHeadshotsRequest` | `src/SportsDataIo/Requests/SoccerV4Headshots/SoccerV4HeadshotsHeadshotsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `HeadshotSoccerApi` | `src/SportsDataIo/Models/HeadshotSoccerApi.cs` |
| `SoccerV4HeadshotsHeadshotsError` | `src/SportsDataIo/Errors/SoccerV4HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

