<!-- Generated file — do not edit; regenerated with the SDK. -->

# SoccerV4Headshots — operations

Accessor: `client.SoccerV4Headshots` · Source: `Api/SoccerV4Headshots.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SoccerV4HeadshotsHeadshots

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `SoccerV4HeadshotsHeadshots(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Headshot>`
- **Error**: `SdkException<SoccerV4HeadshotsHeadshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Headshot` | `Models/Headshot.cs` |
| `SoccerV4HeadshotsHeadshotsError` | `Errors/SoccerV4HeadshotsHeadshotsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

