<!-- Generated file — do not edit; regenerated with the SDK. -->

# NascarV2 — operations

Accessor: `client.NascarV2` · Source: `src/SportsDataIo/Api/NascarV2.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NascarV2DriverDriverProfilesByDriver

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2DriverDriverProfilesByDriver(NascarV2DriverDriverProfilesByDriverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Driverid`
- **Returns**: `Driver`
- **Result**: `Task<ApiResult<Driver, NascarV2DriverDriverProfilesByDriverError>> NascarV2DriverDriverProfilesByDriverAsResult(NascarV2DriverDriverProfilesByDriverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2DriverDriverProfilesByDriverError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2DriverDriverProfilesByDriverRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2DriverDriverProfilesByDriverRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Driver` | `src/SportsDataIo/Models/Driver.cs` |
| `NascarV2DriverDriverProfilesByDriverError` | `src/SportsDataIo/Errors/NascarV2DriverDriverProfilesByDriverError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRace

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRace(NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `IReadOnlyList<DriverRaceProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<DriverRaceProjection>, NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError>> NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceAsResult(NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DriverRaceProjection` | `src/SportsDataIo/Models/DriverRaceProjection.cs` |
| `NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError` | `src/SportsDataIo/Errors/NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2DriversDriverProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2DriversDriverProfilesAll(NascarV2DriversDriverProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Driver>`
- **Result**: `Task<ApiResult<IReadOnlyList<Driver>, NascarV2DriversDriverProfilesAllError>> NascarV2DriversDriverProfilesAllAsResult(NascarV2DriversDriverProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2DriversDriverProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2DriversDriverProfilesAllRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2DriversDriverProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Driver` | `src/SportsDataIo/Models/Driver.cs` |
| `NascarV2DriversDriverProfilesAllError` | `src/SportsDataIo/Errors/NascarV2DriversDriverProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2DriversbyactiveDriversByActive

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2DriversbyactiveDriversByActive(NascarV2DriversbyactiveDriversByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<DriverBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<DriverBasic>, NascarV2DriversbyactiveDriversByActiveError>> NascarV2DriversbyactiveDriversByActiveAsResult(NascarV2DriversbyactiveDriversByActiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2DriversbyactiveDriversByActiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2DriversbyactiveDriversByActiveRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2DriversbyactiveDriversByActiveRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DriverBasic` | `src/SportsDataIo/Models/DriverBasic.cs` |
| `NascarV2DriversbyactiveDriversByActiveError` | `src/SportsDataIo/Errors/NascarV2DriversbyactiveDriversByActiveError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2EntrylistbyraceEntryListByRace

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2EntrylistbyraceEntryListByRace(NascarV2EntrylistbyraceEntryListByRaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `IReadOnlyList<DriverRaceBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<DriverRaceBasic>, NascarV2EntrylistbyraceEntryListByRaceError>> NascarV2EntrylistbyraceEntryListByRaceAsResult(NascarV2EntrylistbyraceEntryListByRaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2EntrylistbyraceEntryListByRaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2EntrylistbyraceEntryListByRaceRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2EntrylistbyraceEntryListByRaceRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DriverRaceBasic` | `src/SportsDataIo/Models/DriverRaceBasic.cs` |
| `NascarV2EntrylistbyraceEntryListByRaceError` | `src/SportsDataIo/Errors/NascarV2EntrylistbyraceEntryListByRaceError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2FantasygamestatsbyraceFantasyPointsByRace

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2FantasygamestatsbyraceFantasyPointsByRace(NascarV2FantasygamestatsbyraceFantasyPointsByRaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `FantasyRace`
- **Result**: `Task<ApiResult<FantasyRace, NascarV2FantasygamestatsbyraceFantasyPointsByRaceError>> NascarV2FantasygamestatsbyraceFantasyPointsByRaceAsResult(NascarV2FantasygamestatsbyraceFantasyPointsByRaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2FantasygamestatsbyraceFantasyPointsByRaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2FantasygamestatsbyraceFantasyPointsByRaceRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2FantasygamestatsbyraceFantasyPointsByRaceRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyRace` | `src/SportsDataIo/Models/FantasyRace.cs` |
| `NascarV2FantasygamestatsbyraceFantasyPointsByRaceError` | `src/SportsDataIo/Errors/NascarV2FantasygamestatsbyraceFantasyPointsByRaceError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2LeaderboardbasicLeaderboardBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2LeaderboardbasicLeaderboardBasic(NascarV2LeaderboardbasicLeaderboardBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `RaceResultBasic`
- **Result**: `Task<ApiResult<RaceResultBasic, NascarV2LeaderboardbasicLeaderboardBasicError>> NascarV2LeaderboardbasicLeaderboardBasicAsResult(NascarV2LeaderboardbasicLeaderboardBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2LeaderboardbasicLeaderboardBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2LeaderboardbasicLeaderboardBasicRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2LeaderboardbasicLeaderboardBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `RaceResultBasic` | `src/SportsDataIo/Models/RaceResultBasic.cs` |
| `NascarV2LeaderboardbasicLeaderboardBasicError` | `src/SportsDataIo/Errors/NascarV2LeaderboardbasicLeaderboardBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2LeaderboardbasicfinalLeaderboardBasicFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2LeaderboardbasicfinalLeaderboardBasicFinal(NascarV2LeaderboardbasicfinalLeaderboardBasicFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `RaceResultBasic`
- **Result**: `Task<ApiResult<RaceResultBasic, NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError>> NascarV2LeaderboardbasicfinalLeaderboardBasicFinalAsResult(NascarV2LeaderboardbasicfinalLeaderboardBasicFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2LeaderboardbasicfinalLeaderboardBasicFinalRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2LeaderboardbasicfinalLeaderboardBasicFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `RaceResultBasic` | `src/SportsDataIo/Models/RaceResultBasic.cs` |
| `NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError` | `src/SportsDataIo/Errors/NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2RaceresultLeaderboardLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2RaceresultLeaderboardLiveFinal(NascarV2RaceresultLeaderboardLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `RaceResult`
- **Result**: `Task<ApiResult<RaceResult, NascarV2RaceresultLeaderboardLiveFinalError>> NascarV2RaceresultLeaderboardLiveFinalAsResult(NascarV2RaceresultLeaderboardLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2RaceresultLeaderboardLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2RaceresultLeaderboardLiveFinalRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2RaceresultLeaderboardLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `RaceResult` | `src/SportsDataIo/Models/RaceResult.cs` |
| `NascarV2RaceresultLeaderboardLiveFinalError` | `src/SportsDataIo/Errors/NascarV2RaceresultLeaderboardLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2RaceresultfinalLeaderboardFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2RaceresultfinalLeaderboardFinal(NascarV2RaceresultfinalLeaderboardFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Raceid`
- **Returns**: `RaceResult`
- **Result**: `Task<ApiResult<RaceResult, NascarV2RaceresultfinalLeaderboardFinalError>> NascarV2RaceresultfinalLeaderboardFinalAsResult(NascarV2RaceresultfinalLeaderboardFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2RaceresultfinalLeaderboardFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2RaceresultfinalLeaderboardFinalRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2RaceresultfinalLeaderboardFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `RaceResult` | `src/SportsDataIo/Models/RaceResult.cs` |
| `NascarV2RaceresultfinalLeaderboardFinalError` | `src/SportsDataIo/Errors/NascarV2RaceresultfinalLeaderboardFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2RacesSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2RacesSchedules(NascarV2RacesSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Race>`
- **Result**: `Task<ApiResult<IReadOnlyList<Race>, NascarV2RacesSchedulesError>> NascarV2RacesSchedulesAsResult(NascarV2RacesSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2RacesSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2RacesSchedulesRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2RacesSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Race` | `src/SportsDataIo/Models/Race.cs` |
| `NascarV2RacesSchedulesError` | `src/SportsDataIo/Errors/NascarV2RacesSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2SeriesSeries

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2SeriesSeries(NascarV2SeriesSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SeriesNascarApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<SeriesNascarApi>, NascarV2SeriesSeriesError>> NascarV2SeriesSeriesAsResult(NascarV2SeriesSeriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2SeriesSeriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2SeriesSeriesRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2SeriesSeriesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SeriesNascarApi` | `src/SportsDataIo/Models/SeriesNascarApi.cs` |
| `NascarV2SeriesSeriesError` | `src/SportsDataIo/Errors/NascarV2SeriesSeriesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### NascarV2TracksTracks

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `NascarV2TracksTracks(NascarV2TracksTracksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<Tracks>`
- **Result**: `Task<ApiResult<IReadOnlyList<Tracks>, NascarV2TracksTracksError>> NascarV2TracksTracksAsResult(NascarV2TracksTracksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<NascarV2TracksTracksError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NascarV2TracksTracksRequest` | `src/SportsDataIo/Requests/NascarV2/NascarV2TracksTracksRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Tracks` | `src/SportsDataIo/Models/Tracks.cs` |
| `NascarV2TracksTracksError` | `src/SportsDataIo/Errors/NascarV2TracksTracksError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

