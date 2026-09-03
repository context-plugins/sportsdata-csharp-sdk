<!-- Generated file — do not edit; regenerated with the SDK. -->

# NascarV2 — operations

Accessor: `client.NascarV2` · Source: `Api/NascarV2.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NascarV2DriverDriverProfilesByDriver

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2DriverDriverProfilesByDriver(Format format, string driverid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Driver`
- **Error**: `SdkException<NascarV2DriverDriverProfilesByDriverError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Driver` | `Models/Driver.cs` |
| `NascarV2DriverDriverProfilesByDriverError` | `Errors/NascarV2DriverDriverProfilesByDriverError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRace

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRace(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DriverRaceProjection>`
- **Error**: `SdkException<NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DriverRaceProjection` | `Models/DriverRaceProjection.cs` |
| `NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError` | `Errors/NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2DriversDriverProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2DriversDriverProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Driver>`
- **Error**: `SdkException<NascarV2DriversDriverProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Driver` | `Models/Driver.cs` |
| `NascarV2DriversDriverProfilesAllError` | `Errors/NascarV2DriversDriverProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2DriversbyactiveDriversByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2DriversbyactiveDriversByActive(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DriverBasic>`
- **Error**: `SdkException<NascarV2DriversbyactiveDriversByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DriverBasic` | `Models/DriverBasic.cs` |
| `NascarV2DriversbyactiveDriversByActiveError` | `Errors/NascarV2DriversbyactiveDriversByActiveError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2EntrylistbyraceEntryListByRace

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2EntrylistbyraceEntryListByRace(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DriverRaceBasic>`
- **Error**: `SdkException<NascarV2EntrylistbyraceEntryListByRaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DriverRaceBasic` | `Models/DriverRaceBasic.cs` |
| `NascarV2EntrylistbyraceEntryListByRaceError` | `Errors/NascarV2EntrylistbyraceEntryListByRaceError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2FantasygamestatsbyraceFantasyPointsByRace

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2FantasygamestatsbyraceFantasyPointsByRace(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `FantasyRace`
- **Error**: `SdkException<NascarV2FantasygamestatsbyraceFantasyPointsByRaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyRace` | `Models/FantasyRace.cs` |
| `NascarV2FantasygamestatsbyraceFantasyPointsByRaceError` | `Errors/NascarV2FantasygamestatsbyraceFantasyPointsByRaceError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2LeaderboardbasicLeaderboardBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2LeaderboardbasicLeaderboardBasic(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `RaceResultBasic`
- **Error**: `SdkException<NascarV2LeaderboardbasicLeaderboardBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `RaceResultBasic` | `Models/RaceResultBasic.cs` |
| `NascarV2LeaderboardbasicLeaderboardBasicError` | `Errors/NascarV2LeaderboardbasicLeaderboardBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2LeaderboardbasicfinalLeaderboardBasicFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2LeaderboardbasicfinalLeaderboardBasicFinal(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `RaceResultBasic`
- **Error**: `SdkException<NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `RaceResultBasic` | `Models/RaceResultBasic.cs` |
| `NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError` | `Errors/NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2RaceresultLeaderboardLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2RaceresultLeaderboardLiveFinal(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `RaceResult`
- **Error**: `SdkException<NascarV2RaceresultLeaderboardLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `RaceResult` | `Models/RaceResult.cs` |
| `NascarV2RaceresultLeaderboardLiveFinalError` | `Errors/NascarV2RaceresultLeaderboardLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2RaceresultfinalLeaderboardFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2RaceresultfinalLeaderboardFinal(Format format, string raceid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `RaceResult`
- **Error**: `SdkException<NascarV2RaceresultfinalLeaderboardFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `RaceResult` | `Models/RaceResult.cs` |
| `NascarV2RaceresultfinalLeaderboardFinalError` | `Errors/NascarV2RaceresultfinalLeaderboardFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2RacesSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2RacesSchedules(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Race>`
- **Error**: `SdkException<NascarV2RacesSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Race` | `Models/Race.cs` |
| `NascarV2RacesSchedulesError` | `Errors/NascarV2RacesSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2SeriesSeries

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2SeriesSeries(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Series1>`
- **Error**: `SdkException<NascarV2SeriesSeriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Series1` | `Models/Series1.cs` |
| `NascarV2SeriesSeriesError` | `Errors/NascarV2SeriesSeriesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### NascarV2TracksTracks

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2TracksTracks(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Tracks>`
- **Error**: `SdkException<NascarV2TracksTracksError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Tracks` | `Models/Tracks.cs` |
| `NascarV2TracksTracksError` | `Errors/NascarV2TracksTracksError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

