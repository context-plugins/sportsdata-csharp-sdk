<!-- Generated file — do not edit; regenerated with the SDK. -->

# GolfV2 — operations

Accessor: `client.GolfV2` · Source: `Api/GolfV2.cs` · 23 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GolfV2CoursesCourses

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2CoursesCourses(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Courses>`
- **Error**: `SdkException<GolfV2CoursesCoursesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Courses` | `Models/Courses.cs` |
| `GolfV2CoursesCoursesError` | `Errors/GolfV2CoursesCoursesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2CurrentseasonSeasonCurrent

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2CurrentseasonSeasonCurrent(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Season7`
- **Error**: `SdkException<GolfV2CurrentseasonSeasonCurrentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Season7` | `Models/Season7.cs` |
| `GolfV2CurrentseasonSeasonCurrentError` | `Errors/GolfV2CurrentseasonSeasonCurrentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlate(Format format, int slateId, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `DfsSlateWithOwnershipProjection`
- **Error**: `SdkException<GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `Models/DfsSlateWithOwnershipProjection.cs` |
| `GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError` | `Errors/GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2DfsslatesbytournamentDfsSlatesByTournament

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2DfsslatesbytournamentDfsSlatesByTournament(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlate2>`
- **Error**: `SdkException<GolfV2DfsslatesbytournamentDfsSlatesByTournamentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlate2` | `Models/DfsSlate2.cs` |
| `GolfV2DfsslatesbytournamentDfsSlatesByTournamentError` | `Errors/GolfV2DfsslatesbytournamentDfsSlatesByTournamentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2FantasygamestatsbytournamentFantasyPointsByTournament

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2FantasygamestatsbytournamentFantasyPointsByTournament(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `FantasyTournament`
- **Error**: `SdkException<GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `FantasyTournament` | `Models/FantasyTournament.cs` |
| `GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError` | `Errors/GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2LeaderboardLeaderboardLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2LeaderboardLeaderboardLiveFinal(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Leaderboard`
- **Error**: `SdkException<GolfV2LeaderboardLeaderboardLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Leaderboard` | `Models/Leaderboard.cs` |
| `GolfV2LeaderboardLeaderboardLiveFinalError` | `Errors/GolfV2LeaderboardLeaderboardLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2LeaderboardbasicLeaderboardBasic

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2LeaderboardbasicLeaderboardBasic(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `LeaderboardBasic`
- **Error**: `SdkException<GolfV2LeaderboardbasicLeaderboardBasicError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `LeaderboardBasic` | `Models/LeaderboardBasic.cs` |
| `GolfV2LeaderboardbasicLeaderboardBasicError` | `Errors/GolfV2LeaderboardbasicLeaderboardBasicError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2LeaderboardbasicfinalLeaderboardBasicFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2LeaderboardbasicfinalLeaderboardBasicFinal(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `LeaderboardBasic`
- **Error**: `SdkException<GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `LeaderboardBasic` | `Models/LeaderboardBasic.cs` |
| `GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError` | `Errors/GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2LeaderboardfinalLeaderboardFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2LeaderboardfinalLeaderboardFinal(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Leaderboard`
- **Error**: `SdkException<GolfV2LeaderboardfinalLeaderboardFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Leaderboard` | `Models/Leaderboard.cs` |
| `GolfV2LeaderboardfinalLeaderboardFinalError` | `Errors/GolfV2LeaderboardfinalLeaderboardFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2NewsNews

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2NewsNews(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News2>`
- **Error**: `SdkException<GolfV2NewsNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News2` | `Models/News2.cs` |
| `GolfV2NewsNewsError` | `Errors/GolfV2NewsNewsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2NewsbydateNewsByDate

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2NewsbydateNewsByDate(Format format, string date, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<News2>`
- **Error**: `SdkException<GolfV2NewsbydateNewsByDateError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `News2` | `Models/News2.cs` |
| `GolfV2NewsbydateNewsByDateError` | `Errors/GolfV2NewsbydateNewsByDateError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2PlayerPlayer

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayerPlayer(Format format, string playerid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `Player8`
- **Error**: `SdkException<GolfV2PlayerPlayerError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player8` | `Models/Player8.cs` |
| `GolfV2PlayerPlayerError` | `Errors/GolfV2PlayerPlayerError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2PlayersPlayerProfilesAll

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayersPlayerProfilesAll(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Player8>`
- **Error**: `SdkException<GolfV2PlayersPlayerProfilesAllError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Player8` | `Models/Player8.cs` |
| `GolfV2PlayersPlayerProfilesAllError` | `Errors/GolfV2PlayersPlayerProfilesAllError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2PlayerseasonstatsPlayerSeasonStats

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayerseasonstatsPlayerSeasonStats(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason9>`
- **Error**: `SdkException<GolfV2PlayerseasonstatsPlayerSeasonStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason9` | `Models/PlayerSeason9.cs` |
| `GolfV2PlayerseasonstatsPlayerSeasonStatsError` | `Errors/GolfV2PlayerseasonstatsPlayerSeasonStatsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinal(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerTournamentBasic>`
- **Error**: `SdkException<GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerTournamentBasic` | `Models/PlayerTournamentBasic.cs` |
| `GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError` | `Errors/GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinal(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerTournamentBasic>`
- **Error**: `SdkException<GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerTournamentBasic` | `Models/PlayerTournamentBasic.cs` |
| `GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError` | `Errors/GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournament

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournament(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerTournamentProjection>`
- **Error**: `SdkException<GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerTournamentProjection` | `Models/PlayerTournamentProjection.cs` |
| `GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError` | `Errors/GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinal(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TournamentRound>`
- **Error**: `SdkException<GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentRound` | `Models/TournamentRound.cs` |
| `GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError` | `Errors/GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinal

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinal(Format format, string tournamentid, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<TournamentRound>`
- **Error**: `SdkException<GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `TournamentRound` | `Models/TournamentRound.cs` |
| `GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError` | `Errors/GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2RankingsRankings

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2RankingsRankings(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<PlayerSeason9>`
- **Error**: `SdkException<GolfV2RankingsRankingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `PlayerSeason9` | `Models/PlayerSeason9.cs` |
| `GolfV2RankingsRankingsError` | `Errors/GolfV2RankingsRankingsError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2TournamentsScheduleBySeason

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2TournamentsScheduleBySeason(Format format, string season, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Tournament1>`
- **Error**: `SdkException<GolfV2TournamentsScheduleBySeasonError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Tournament1` | `Models/Tournament1.cs` |
| `GolfV2TournamentsScheduleBySeasonError` | `Errors/GolfV2TournamentsScheduleBySeasonError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2TournamentsSchedules

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2TournamentsSchedules(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<Tournament1>`
- **Error**: `SdkException<GolfV2TournamentsSchedulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `Tournament1` | `Models/Tournament1.cs` |
| `GolfV2TournamentsSchedulesError` | `Errors/GolfV2TournamentsSchedulesError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

### GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcoming

- **Auth**: `options.ApiKeyHeader` OR `options.ApiKeyQuery`
- **Signature**: `GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcoming(Format format, RequestOptions? requestOptions = null, CancellationToken ct = default)`
- **Returns**: `IReadOnlyList<DfsSlateWithOwnershipProjection>`
- **Error**: `SdkException<GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnauthorized(out Unauthorized)` [401] · `TryGetRawError(out RawError)` [fallback]

| Type | Source |
| --- | --- |
| `Format` | `Models/Enums/Format.cs` |
| `DfsSlateWithOwnershipProjection` | `Models/DfsSlateWithOwnershipProjection.cs` |
| `GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError` | `Errors/GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError.cs` |
| `Unauthorized` | `Models/Unauthorized.cs` |

