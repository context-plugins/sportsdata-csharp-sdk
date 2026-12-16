<!-- Generated file — do not edit; regenerated with the SDK. -->

# MmaV3Scores — operations

Accessor: `client.MmaV3Scores` · Source: `src/SportsDataIo/Api/MmaV3Scores.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MmaV3ScoresEvent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresEvent(MmaV3ScoresEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Eventid`
- **Returns**: `EventDetail`
- **Result**: `Task<ApiResult<EventDetail, MmaV3ScoresEventError>> MmaV3ScoresEventAsResult(MmaV3ScoresEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3ScoresEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3ScoresEventRequest` | `src/SportsDataIo/Requests/MmaV3Scores/MmaV3ScoresEventRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `EventDetail` | `src/SportsDataIo/Models/EventDetail.cs` |
| `MmaV3ScoresEventError` | `src/SportsDataIo/Errors/MmaV3ScoresEventError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3ScoresFighterProfileByFighter

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresFighterProfileByFighter(MmaV3ScoresFighterProfileByFighterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Fighterid`
- **Returns**: `Fighter`
- **Result**: `Task<ApiResult<Fighter, MmaV3ScoresFighterProfileByFighterError>> MmaV3ScoresFighterProfileByFighterAsResult(MmaV3ScoresFighterProfileByFighterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3ScoresFighterProfileByFighterError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3ScoresFighterProfileByFighterRequest` | `src/SportsDataIo/Requests/MmaV3Scores/MmaV3ScoresFighterProfileByFighterRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Fighter` | `src/SportsDataIo/Models/Fighter.cs` |
| `MmaV3ScoresFighterProfileByFighterError` | `src/SportsDataIo/Errors/MmaV3ScoresFighterProfileByFighterError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3ScoresFighterProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresFighterProfilesAll(MmaV3ScoresFighterProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Fighter>`
- **Result**: `Task<ApiResult<IReadOnlyList<Fighter>, MmaV3ScoresFighterProfilesAllError>> MmaV3ScoresFighterProfilesAllAsResult(MmaV3ScoresFighterProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3ScoresFighterProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3ScoresFighterProfilesAllRequest` | `src/SportsDataIo/Requests/MmaV3Scores/MmaV3ScoresFighterProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Fighter` | `src/SportsDataIo/Models/Fighter.cs` |
| `MmaV3ScoresFighterProfilesAllError` | `src/SportsDataIo/Errors/MmaV3ScoresFighterProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3ScoresFighterProfilesBasicAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresFighterProfilesBasicAll(MmaV3ScoresFighterProfilesBasicAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<FighterBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<FighterBasic>, MmaV3ScoresFighterProfilesBasicAllError>> MmaV3ScoresFighterProfilesBasicAllAsResult(MmaV3ScoresFighterProfilesBasicAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3ScoresFighterProfilesBasicAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3ScoresFighterProfilesBasicAllRequest` | `src/SportsDataIo/Requests/MmaV3Scores/MmaV3ScoresFighterProfilesBasicAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FighterBasic` | `src/SportsDataIo/Models/FighterBasic.cs` |
| `MmaV3ScoresFighterProfilesBasicAllError` | `src/SportsDataIo/Errors/MmaV3ScoresFighterProfilesBasicAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3ScoresLeagues

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresLeagues(MmaV3ScoresLeaguesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<League>`
- **Result**: `Task<ApiResult<IReadOnlyList<League>, MmaV3ScoresLeaguesError>> MmaV3ScoresLeaguesAsResult(MmaV3ScoresLeaguesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3ScoresLeaguesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3ScoresLeaguesRequest` | `src/SportsDataIo/Requests/MmaV3Scores/MmaV3ScoresLeaguesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `League` | `src/SportsDataIo/Models/League.cs` |
| `MmaV3ScoresLeaguesError` | `src/SportsDataIo/Errors/MmaV3ScoresLeaguesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### MmaV3ScoresSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `MmaV3ScoresSchedules(MmaV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `League`, `Season`
- **Returns**: `IReadOnlyList<Event>`
- **Result**: `Task<ApiResult<IReadOnlyList<Event>, MmaV3ScoresSchedulesError>> MmaV3ScoresSchedulesAsResult(MmaV3ScoresSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MmaV3ScoresSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MmaV3ScoresSchedulesRequest` | `src/SportsDataIo/Requests/MmaV3Scores/MmaV3ScoresSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Event` | `src/SportsDataIo/Models/Event.cs` |
| `MmaV3ScoresSchedulesError` | `src/SportsDataIo/Errors/MmaV3ScoresSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

