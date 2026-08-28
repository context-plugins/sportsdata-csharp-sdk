<!-- Generated file — do not edit; regenerated with the SDK. -->

# CwbbV3Scores — operations

Accessor: `client.CwbbV3Scores` · Source: `Api/CwbbV3Scores.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CwbbV3ScoresAreAnyGamesInProgress

- **Signature**: `CwbbV3ScoresAreAnyGamesInProgress(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `bool`
- **Error**: `SdkException<CwbbV3ScoresAreAnyGamesInProgressError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `CwbbV3ScoresAreAnyGamesInProgressError` | `Errors/CwbbV3ScoresAreAnyGamesInProgressError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CwbbV3ScoresGamesByDateFinal

- **Signature**: `CwbbV3ScoresGamesByDateFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game5>`
- **Error**: `SdkException<CwbbV3ScoresGamesByDateFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game5` | `Models/Game5.cs` |
| `CwbbV3ScoresGamesByDateFinalError` | `Errors/CwbbV3ScoresGamesByDateFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CwbbV3ScoresGamesByDateLiveFinal

- **Signature**: `CwbbV3ScoresGamesByDateLiveFinal(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game5>`
- **Error**: `SdkException<CwbbV3ScoresGamesByDateLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game5` | `Models/Game5.cs` |
| `CwbbV3ScoresGamesByDateLiveFinalError` | `Errors/CwbbV3ScoresGamesByDateLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CwbbV3ScoresLeagueHierarchy

- **Signature**: `CwbbV3ScoresLeagueHierarchy(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Conference>`
- **Error**: `SdkException<CwbbV3ScoresLeagueHierarchyError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Conference` | `Models/Conference.cs` |
| `CwbbV3ScoresLeagueHierarchyError` | `Errors/CwbbV3ScoresLeagueHierarchyError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CwbbV3ScoresSchedules

- **Signature**: `CwbbV3ScoresSchedules(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Game5>`
- **Error**: `SdkException<CwbbV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Game5` | `Models/Game5.cs` |
| `CwbbV3ScoresSchedulesError` | `Errors/CwbbV3ScoresSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CwbbV3ScoresSchedulesBasic

- **Signature**: `CwbbV3ScoresSchedulesBasic(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<ScheduleBasic2>`
- **Error**: `SdkException<CwbbV3ScoresSchedulesBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `ScheduleBasic2` | `Models/ScheduleBasic2.cs` |
| `CwbbV3ScoresSchedulesBasicError` | `Errors/CwbbV3ScoresSchedulesBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CwbbV3ScoresSeasonCurrent

- **Signature**: `CwbbV3ScoresSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Season2`
- **Error**: `SdkException<CwbbV3ScoresSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Season2` | `Models/Season2.cs` |
| `CwbbV3ScoresSeasonCurrentError` | `Errors/CwbbV3ScoresSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### CwbbV3ScoresTeamProfilesAll

- **Signature**: `CwbbV3ScoresTeamProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Team2>`
- **Error**: `SdkException<CwbbV3ScoresTeamProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Team2` | `Models/Team2.cs` |
| `CwbbV3ScoresTeamProfilesAllError` | `Errors/CwbbV3ScoresTeamProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

