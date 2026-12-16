<!-- Generated file — do not edit; regenerated with the SDK. -->

# GolfV2 — operations

Accessor: `client.GolfV2` · Source: `src/SportsDataIo/Api/GolfV2.cs` · 23 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GolfV2CoursesCourses

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2CoursesCourses(GolfV2CoursesCoursesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<Courses>`
- **Result**: `Task<ApiResult<IReadOnlyList<Courses>, GolfV2CoursesCoursesError>> GolfV2CoursesCoursesAsResult(GolfV2CoursesCoursesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2CoursesCoursesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2CoursesCoursesRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2CoursesCoursesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Courses` | `src/SportsDataIo/Models/Courses.cs` |
| `GolfV2CoursesCoursesError` | `src/SportsDataIo/Errors/GolfV2CoursesCoursesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2CurrentseasonSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2CurrentseasonSeasonCurrent(GolfV2CurrentseasonSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SeasonGolfApi`
- **Result**: `Task<ApiResult<SeasonGolfApi, GolfV2CurrentseasonSeasonCurrentError>> GolfV2CurrentseasonSeasonCurrentAsResult(GolfV2CurrentseasonSeasonCurrentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2CurrentseasonSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2CurrentseasonSeasonCurrentRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2CurrentseasonSeasonCurrentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `SeasonGolfApi` | `src/SportsDataIo/Models/SeasonGolfApi.cs` |
| `GolfV2CurrentseasonSeasonCurrentError` | `src/SportsDataIo/Errors/GolfV2CurrentseasonSeasonCurrentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlate(GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SlateId`
- **Returns**: `DfsSlateWithOwnershipProjectionGolfApi`
- **Result**: `Task<ApiResult<DfsSlateWithOwnershipProjectionGolfApi, GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError>> GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateAsResult(GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjectionGolfApi` | `src/SportsDataIo/Models/DfsSlateWithOwnershipProjectionGolfApi.cs` |
| `GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError` | `src/SportsDataIo/Errors/GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2DfsslatesbytournamentDfsSlatesByTournament

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2DfsslatesbytournamentDfsSlatesByTournament(GolfV2DfsslatesbytournamentDfsSlatesByTournamentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `IReadOnlyList<DfsSlateGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateGolfApi>, GolfV2DfsslatesbytournamentDfsSlatesByTournamentError>> GolfV2DfsslatesbytournamentDfsSlatesByTournamentAsResult(GolfV2DfsslatesbytournamentDfsSlatesByTournamentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2DfsslatesbytournamentDfsSlatesByTournamentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2DfsslatesbytournamentDfsSlatesByTournamentRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2DfsslatesbytournamentDfsSlatesByTournamentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateGolfApi` | `src/SportsDataIo/Models/DfsSlateGolfApi.cs` |
| `GolfV2DfsslatesbytournamentDfsSlatesByTournamentError` | `src/SportsDataIo/Errors/GolfV2DfsslatesbytournamentDfsSlatesByTournamentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2FantasygamestatsbytournamentFantasyPointsByTournament

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2FantasygamestatsbytournamentFantasyPointsByTournament(GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `FantasyTournament`
- **Result**: `Task<ApiResult<FantasyTournament, GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError>> GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentAsResult(GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `FantasyTournament` | `src/SportsDataIo/Models/FantasyTournament.cs` |
| `GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError` | `src/SportsDataIo/Errors/GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2LeaderboardLeaderboardLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2LeaderboardLeaderboardLiveFinal(GolfV2LeaderboardLeaderboardLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `Leaderboard`
- **Result**: `Task<ApiResult<Leaderboard, GolfV2LeaderboardLeaderboardLiveFinalError>> GolfV2LeaderboardLeaderboardLiveFinalAsResult(GolfV2LeaderboardLeaderboardLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2LeaderboardLeaderboardLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2LeaderboardLeaderboardLiveFinalRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2LeaderboardLeaderboardLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Leaderboard` | `src/SportsDataIo/Models/Leaderboard.cs` |
| `GolfV2LeaderboardLeaderboardLiveFinalError` | `src/SportsDataIo/Errors/GolfV2LeaderboardLeaderboardLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2LeaderboardbasicLeaderboardBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2LeaderboardbasicLeaderboardBasic(GolfV2LeaderboardbasicLeaderboardBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `LeaderboardBasic`
- **Result**: `Task<ApiResult<LeaderboardBasic, GolfV2LeaderboardbasicLeaderboardBasicError>> GolfV2LeaderboardbasicLeaderboardBasicAsResult(GolfV2LeaderboardbasicLeaderboardBasicRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2LeaderboardbasicLeaderboardBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2LeaderboardbasicLeaderboardBasicRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2LeaderboardbasicLeaderboardBasicRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `LeaderboardBasic` | `src/SportsDataIo/Models/LeaderboardBasic.cs` |
| `GolfV2LeaderboardbasicLeaderboardBasicError` | `src/SportsDataIo/Errors/GolfV2LeaderboardbasicLeaderboardBasicError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2LeaderboardbasicfinalLeaderboardBasicFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2LeaderboardbasicfinalLeaderboardBasicFinal(GolfV2LeaderboardbasicfinalLeaderboardBasicFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `LeaderboardBasic`
- **Result**: `Task<ApiResult<LeaderboardBasic, GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError>> GolfV2LeaderboardbasicfinalLeaderboardBasicFinalAsResult(GolfV2LeaderboardbasicfinalLeaderboardBasicFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2LeaderboardbasicfinalLeaderboardBasicFinalRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2LeaderboardbasicfinalLeaderboardBasicFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `LeaderboardBasic` | `src/SportsDataIo/Models/LeaderboardBasic.cs` |
| `GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError` | `src/SportsDataIo/Errors/GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2LeaderboardfinalLeaderboardFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2LeaderboardfinalLeaderboardFinal(GolfV2LeaderboardfinalLeaderboardFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `Leaderboard`
- **Result**: `Task<ApiResult<Leaderboard, GolfV2LeaderboardfinalLeaderboardFinalError>> GolfV2LeaderboardfinalLeaderboardFinalAsResult(GolfV2LeaderboardfinalLeaderboardFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2LeaderboardfinalLeaderboardFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2LeaderboardfinalLeaderboardFinalRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2LeaderboardfinalLeaderboardFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `Leaderboard` | `src/SportsDataIo/Models/Leaderboard.cs` |
| `GolfV2LeaderboardfinalLeaderboardFinalError` | `src/SportsDataIo/Errors/GolfV2LeaderboardfinalLeaderboardFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2NewsNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2NewsNews(GolfV2NewsNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<NewsGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsGolfApi>, GolfV2NewsNewsError>> GolfV2NewsNewsAsResult(GolfV2NewsNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2NewsNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2NewsNewsRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2NewsNewsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsGolfApi` | `src/SportsDataIo/Models/NewsGolfApi.cs` |
| `GolfV2NewsNewsError` | `src/SportsDataIo/Errors/GolfV2NewsNewsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2NewsbydateNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2NewsbydateNewsByDate(GolfV2NewsbydateNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Date`
- **Returns**: `IReadOnlyList<NewsGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<NewsGolfApi>, GolfV2NewsbydateNewsByDateError>> GolfV2NewsbydateNewsByDateAsResult(GolfV2NewsbydateNewsByDateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2NewsbydateNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2NewsbydateNewsByDateRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2NewsbydateNewsByDateRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `NewsGolfApi` | `src/SportsDataIo/Models/NewsGolfApi.cs` |
| `GolfV2NewsbydateNewsByDateError` | `src/SportsDataIo/Errors/GolfV2NewsbydateNewsByDateError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2PlayerPlayer

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayerPlayer(GolfV2PlayerPlayerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Playerid`
- **Returns**: `PlayerGolfApi`
- **Result**: `Task<ApiResult<PlayerGolfApi, GolfV2PlayerPlayerError>> GolfV2PlayerPlayerAsResult(GolfV2PlayerPlayerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2PlayerPlayerError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2PlayerPlayerRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2PlayerPlayerRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGolfApi` | `src/SportsDataIo/Models/PlayerGolfApi.cs` |
| `GolfV2PlayerPlayerError` | `src/SportsDataIo/Errors/GolfV2PlayerPlayerError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2PlayersPlayerProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayersPlayerProfilesAll(GolfV2PlayersPlayerProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<PlayerGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerGolfApi>, GolfV2PlayersPlayerProfilesAllError>> GolfV2PlayersPlayerProfilesAllAsResult(GolfV2PlayersPlayerProfilesAllRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2PlayersPlayerProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2PlayersPlayerProfilesAllRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2PlayersPlayerProfilesAllRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerGolfApi` | `src/SportsDataIo/Models/PlayerGolfApi.cs` |
| `GolfV2PlayersPlayerProfilesAllError` | `src/SportsDataIo/Errors/GolfV2PlayersPlayerProfilesAllError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2PlayerseasonstatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayerseasonstatsPlayerSeasonStats(GolfV2PlayerseasonstatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonGolfApi>, GolfV2PlayerseasonstatsPlayerSeasonStatsError>> GolfV2PlayerseasonstatsPlayerSeasonStatsAsResult(GolfV2PlayerseasonstatsPlayerSeasonStatsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2PlayerseasonstatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2PlayerseasonstatsPlayerSeasonStatsRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2PlayerseasonstatsPlayerSeasonStatsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonGolfApi` | `src/SportsDataIo/Models/PlayerSeasonGolfApi.cs` |
| `GolfV2PlayerseasonstatsPlayerSeasonStatsError` | `src/SportsDataIo/Errors/GolfV2PlayerseasonstatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinal(GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `IReadOnlyList<PlayerTournamentBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerTournamentBasic>, GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError>> GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalAsResult(GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerTournamentBasic` | `src/SportsDataIo/Models/PlayerTournamentBasic.cs` |
| `GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError` | `src/SportsDataIo/Errors/GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinal(GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `IReadOnlyList<PlayerTournamentBasic>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerTournamentBasic>, GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError>> GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalAsResult(GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerTournamentBasic` | `src/SportsDataIo/Models/PlayerTournamentBasic.cs` |
| `GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError` | `src/SportsDataIo/Errors/GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournament

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournament(GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `IReadOnlyList<PlayerTournamentProjection>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerTournamentProjection>, GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError>> GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentAsResult(GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerTournamentProjection` | `src/SportsDataIo/Models/PlayerTournamentProjection.cs` |
| `GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError` | `src/SportsDataIo/Errors/GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinal(GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `IReadOnlyList<TournamentRound>`
- **Result**: `Task<ApiResult<IReadOnlyList<TournamentRound>, GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError>> GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalAsResult(GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentRound` | `src/SportsDataIo/Models/TournamentRound.cs` |
| `GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError` | `src/SportsDataIo/Errors/GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinal(GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tournamentid`
- **Returns**: `IReadOnlyList<TournamentRound>`
- **Result**: `Task<ApiResult<IReadOnlyList<TournamentRound>, GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError>> GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalAsResult(GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentRound` | `src/SportsDataIo/Models/TournamentRound.cs` |
| `GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError` | `src/SportsDataIo/Errors/GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2RankingsRankings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2RankingsRankings(GolfV2RankingsRankingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<PlayerSeasonGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<PlayerSeasonGolfApi>, GolfV2RankingsRankingsError>> GolfV2RankingsRankingsAsResult(GolfV2RankingsRankingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2RankingsRankingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2RankingsRankingsRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2RankingsRankingsRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `PlayerSeasonGolfApi` | `src/SportsDataIo/Models/PlayerSeasonGolfApi.cs` |
| `GolfV2RankingsRankingsError` | `src/SportsDataIo/Errors/GolfV2RankingsRankingsError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2TournamentsScheduleBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2TournamentsScheduleBySeason(GolfV2TournamentsScheduleBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Season`
- **Returns**: `IReadOnlyList<TournamentGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TournamentGolfApi>, GolfV2TournamentsScheduleBySeasonError>> GolfV2TournamentsScheduleBySeasonAsResult(GolfV2TournamentsScheduleBySeasonRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2TournamentsScheduleBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2TournamentsScheduleBySeasonRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2TournamentsScheduleBySeasonRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentGolfApi` | `src/SportsDataIo/Models/TournamentGolfApi.cs` |
| `GolfV2TournamentsScheduleBySeasonError` | `src/SportsDataIo/Errors/GolfV2TournamentsScheduleBySeasonError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2TournamentsSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2TournamentsSchedules(GolfV2TournamentsSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<TournamentGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<TournamentGolfApi>, GolfV2TournamentsSchedulesError>> GolfV2TournamentsSchedulesAsResult(GolfV2TournamentsSchedulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2TournamentsSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2TournamentsSchedulesRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2TournamentsSchedulesRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `TournamentGolfApi` | `src/SportsDataIo/Models/TournamentGolfApi.cs` |
| `GolfV2TournamentsSchedulesError` | `src/SportsDataIo/Errors/GolfV2TournamentsSchedulesError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

### GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcoming(GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<DfsSlateWithOwnershipProjectionGolfApi>`
- **Result**: `Task<ApiResult<IReadOnlyList<DfsSlateWithOwnershipProjectionGolfApi>, GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError>> GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingAsResult(GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value)` [401] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingRequest` | `src/SportsDataIo/Requests/GolfV2/GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingRequest.cs` |
| `Format` | `src/SportsDataIo/Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjectionGolfApi` | `src/SportsDataIo/Models/DfsSlateWithOwnershipProjectionGolfApi.cs` |
| `GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError` | `src/SportsDataIo/Errors/GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError.cs` |
| `Unauthorized` | `src/SportsDataIo/Models/Unauthorized.cs` |

