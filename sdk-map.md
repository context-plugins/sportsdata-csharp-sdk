<!-- Generated file — do not edit; regenerated with the SDK. -->

# SDK map — SportsDataIO (.NET)

> A generated table of contents for this SDK. Consult this map and its sub-pages to learn signatures, error types, and server/auth wiring **by lookup**. Model shapes and enum values are *not* duplicated here — the map names the file declaring each type; read the shape there. The compiler is the backstop: a wrong name fails to build.

|  |  |
| --- | --- |
| SDK display name | SportsDataIO |
| Root namespace | `SportsDataIo` |
| Target framework | `netstandard2.0` (C# `LangVersion 14`, `Nullable enable`) |
| API spec version | `1.0` |
| Generator | APIMatic |

Staleness check: the API spec version above changes when the SDK is regenerated from a new spec. If a lookup here fails to compile, trust the compiler and re-read the source file named in the row.

All `Source` paths on this map and its sub-pages are relative to the **SDK root** — the directory holding this file — never to the page that carries them; the project file is `src/SportsDataIo/SportsDataIo.csproj`. Open them as-is from the SDK root, from any page; if the SDK sits under a subdirectory of a larger repo, prefix that subdirectory.

---

## Getting a client

```csharp
var httpClient = new HttpClient();
// TODO: configure more client options here
var options = new SportsDataIoClientOptions
{
    ApiKeyHeader = "YOUR_API_KEY",
    ApiKeyQuery = "YOUR_API_KEY",
    Environment = ServerEnvironment.Production,
};
var client = new SportsDataIoClient(httpClient, options);
```

DI alternative (`services.AddSportsDataIoClient`):

```csharp
services.AddSportsDataIoClient(options =>
{
    options.ApiKeyHeader = "YOUR_API_KEY";
    options.ApiKeyQuery = "YOUR_API_KEY";
    options.Environment = ServerEnvironment.Production;
    // TODO: configure more client options here
});
```

Every API group is a property on the client (e.g. `client.CbbV3Odds`). Source: `src/SportsDataIo/SportsDataIoClient.cs`. The only constructor is `SportsDataIoClient(HttpClient httpClient, SportsDataIoClientOptions options)`.

All `SportsDataIoClientOptions` properties (source: `src/SportsDataIo/SportsDataIoClientOptions.cs`):

| Property | Type |
| --- | --- |
| `Environment` | `ServerEnvironment` |
| `Retry` | `RetryOptions` |
| `Logging` | `LoggingOptions` |
| `TimeProvider` | `TimeProvider` |
| `Server` | `ServerOptions` |
| `StreamReadTimeout` | `TimeSpan?` |
| `Hooks` | `IReadOnlyList<SdkHook>` |
| `ApiKeyHeader` | `string?` |
| `ApiKeyQuery` | `string?` |

`ServerEnvironment` (source: `src/SportsDataIo/Servers/ServerEnvironment.cs`, namespace `SportsDataIo.Servers`)

`RetryOptions` members (namespace `SportsDataIo.Core.Configuration` — add `using SportsDataIo.Core.Configuration;`; source: `src/SportsDataIo/Core/Configuration/RetryOptions.cs`; all members are `required`, so build a full instance or start from `RetryOptions.Default()`):

| Member | Type |
| --- | --- |
| `StatusCodesToRetry` | `IReadOnlyList<HttpStatusCode>` |
| `HttpMethodsToRetry` | `IReadOnlyList<HttpMethod>` |
| `MaxRetries` | `int` |
| `Delay` | `TimeSpan` |
| `Timeout` | `TimeSpan?` |
| `BackOffFactor` | `int` |
| `UseExponentialBackoff` | `bool` |
| `MaxJitter` | `TimeSpan` |
| `OnRetry` | `Action<RetryAttempt>?` |

---

## Error-handling model (read once — applies to every operation)

Operations are **throw-based**. On an error status the SDK throws `ApiException<TError>` (`src/SportsDataIo/Core/Exceptions/ApiException.cs`, namespace `SportsDataIo.Core.Exceptions`) exposing `.Error` of type `TError` beside the `StatusCode`, `Headers` and `ContentType` of the response. There are two cases:

- **Case A — typed error.** `TError` is a generated `…Error : ApiError` class (namespace `SportsDataIo.Errors`) with status-specific `TryGet…(out …)` accessors (each returns `true` when that shape is present) plus the inherited `TryGetRawError(out RawError)` fallback. The operation blocks name the exact `TryGet…` methods and the HTTP status each maps to.
- **Case B — raw error.** `TError` is `RawError` (`src/SportsDataIo/Core/ErrorResponse/RawError.cs`, namespace `SportsDataIo.Core.ErrorResponse`): `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?`.

⚠ Each of the three lives in its own namespace. `src/SportsDataIo/Core/` holds several namespaces, so a catch block naming `ApiException<T>`, a typed `{Operation}Error` and `RawError` together needs a `using` for each.

`ApiException<TError>` is one leaf of the `SdkException` family (`src/SportsDataIo/Core/Exceptions/SdkException.cs`): a request that produced no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match its declared type as `ResponseDeserializationException`, and a credential that could not be applied as `AuthSchemeException`. Every one of them names the failed call. The full table is in [README → Error Handling](README.md#error-handling).

Core error types (`src/SportsDataIo/Core/ErrorResponse/`) — public members with their **declared types**, verbatim from source:

| Type | Public members | Source |
| --- | --- | --- |
| `ApiError` — abstract base of the 741 typed error classes in `src/SportsDataIo/Errors/` | `TryGetRawError(out RawError error): bool` | `src/SportsDataIo/Core/ErrorResponse/ApiError.cs` |
| `RawError` | `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | `src/SportsDataIo/Core/ErrorResponse/RawError.cs` |

Typed-error payload shapes (the `out` types in each operation page's error-accessor cells) are ordinary records/unions — no special handling. The operation's **Type sources** table gives the file that declares each one; read field names, declared types, and JSON wire names there, as for any other model.

```csharp
try
{
    var response = await client.CbbV3Odds.CbbV3OddsAlternateMarketPreGameOddsByDate(
        new CbbV3OddsAlternateMarketPreGameOddsByDateRequest { Format = Format.Json, Date = "some example string" });
}
catch (ApiException<CbbV3OddsAlternateMarketPreGameOddsByDateError> ex)
{
    // Case A — typed error
    if (ex.Error.TryGetUnauthorized(out var error))
    {
        // Handle 401
    }
    else if (ex.Error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
catch (ApiException<RawError> ex)
{
    // Case B — raw error
    // ex.Error.StatusCode, ex.Error.ReadAsString(), ex.Error.ReadAsJson<T>()
}
```

**No-throw (`…Result`) variants: absent across this SDK** — every operation is throw-only. Of **741 operations**, **741 are Case A (typed)** and **0 are Case B (raw)**.

---

## Operations — by controller (50 groups, 741 operations)

Each links to a sub-page with one row per operation: signature, the request record's required members, query-param wire names, return type, error Case A/B, and Case A's typed accessors with their statuses. Each operation also carries a **Type sources** table — every type it names, with the file that declares it — so resolving a body, return, or error payload to its source is a lookup, never a search. `RawError` is excluded there (its members and path are above); an operation with no table names nothing but primitives and `RawError`.

**Each row states what is specific to its operation. Everything below holds for EVERY operation unless that operation's row says otherwise, so a row silent on one of these points is telling you the default here applies — take it and move on rather than opening the source to confirm it.**

| Applies to every operation | Stated where | A row appears only when |
| --- | --- | --- |
| **Throw-only** — no `…Result`/no-throw variant exists anywhere in this SDK | this page, Error-handling model | a no-throw sibling exists (none do at this SDK version) |
| **No pagination** — the operation returns a single response, not a `Pageable` | here | pagination is offered — the block carries a **Pagination** bullet naming the posture (page-, offset-, cursor- or link-based, or the `page`-without-page-size case) |
| **Case B error accessors are always these four** — `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | the `RawError` row above | never — a `Case B` label always implies exactly these four; Case A rows list their own typed accessors |
| **Server group `Default`** — base URL per Servers & auth below | here | the operation is on another group — its block carries a **Server group** bullet |
| **Inputs are one request record** — an operation that takes input takes a single request record as its first parameter; build it with an object initializer, using the property names in the record's source (its file is in the operation's **Type sources**). A member the row does not list as required is optional or already carries the spec's default | here | never — it always holds |

**The HTTP verb and route live on the operation itself**, in the source file named at the top of its operations page. This map is method-first: the C# method is the interface you call. When something wire-level needs the route — reproducing a raw request, pointing the client at a mock, reading a provider-side log — read it from that file; do not reconstruct it from memory or infer it from the method name.

**The endpoint's behavioural prose lives there too**, as the XML `<remarks>` on the method. Rows here give you the contract — names, types, shapes, errors. Where an operation's *semantics* decide what you must pass — a parameter whose value changes server-side behaviour, an ordering or exclusivity rule between fields — that is what `<remarks>` settles; read it there rather than filling it in from memory.

| Controller (`client.X`) | Ops | Page |
| --- | --- | --- |
| `CbbV3Odds` | 34 | [map/operations/CbbV3Odds.md](map/operations/CbbV3Odds.md) |
| `CbbV3Scores` | 22 | [map/operations/CbbV3Scores.md](map/operations/CbbV3Scores.md) |
| `CbbV3Stats` | 11 | [map/operations/CbbV3Stats.md](map/operations/CbbV3Stats.md) |
| `CfbV3Odds` | 34 | [map/operations/CfbV3Odds.md](map/operations/CfbV3Odds.md) |
| `CfbV3Scores` | 26 | [map/operations/CfbV3Scores.md](map/operations/CfbV3Scores.md) |
| `CfbV3Stats` | 13 | [map/operations/CfbV3Stats.md](map/operations/CfbV3Stats.md) |
| `CwbbV3Scores` | 8 | [map/operations/CwbbV3Scores.md](map/operations/CwbbV3Scores.md) |
| `GolfV2` | 23 | [map/operations/GolfV2.md](map/operations/GolfV2.md) |
| `GolfV3Headshots` | 1 | [map/operations/GolfV3Headshots.md](map/operations/GolfV3Headshots.md) |
| `GolfV3Odds` | 21 | [map/operations/GolfV3Odds.md](map/operations/GolfV3Odds.md) |
| `GolfV3RotoBallerPremiumNews` | 2 | [map/operations/GolfV3RotoBallerPremiumNews.md](map/operations/GolfV3RotoBallerPremiumNews.md) |
| `MlbV3Headshots` | 1 | [map/operations/MlbV3Headshots.md](map/operations/MlbV3Headshots.md) |
| `MlbV3Odds` | 34 | [map/operations/MlbV3Odds.md](map/operations/MlbV3Odds.md) |
| `MlbV3PlayByPlay` | 3 | [map/operations/MlbV3PlayByPlay.md](map/operations/MlbV3PlayByPlay.md) |
| `MlbV3Projections` | 8 | [map/operations/MlbV3Projections.md](map/operations/MlbV3Projections.md) |
| `MlbV3RotoBallerPremiumNews` | 2 | [map/operations/MlbV3RotoBallerPremiumNews.md](map/operations/MlbV3RotoBallerPremiumNews.md) |
| `MlbV3Scores` | 26 | [map/operations/MlbV3Scores.md](map/operations/MlbV3Scores.md) |
| `MlbV3Stats` | 17 | [map/operations/MlbV3Stats.md](map/operations/MlbV3Stats.md) |
| `MmaV3Odds` | 10 | [map/operations/MmaV3Odds.md](map/operations/MmaV3Odds.md) |
| `MmaV3Scores` | 6 | [map/operations/MmaV3Scores.md](map/operations/MmaV3Scores.md) |
| `MmaV3Stats` | 4 | [map/operations/MmaV3Stats.md](map/operations/MmaV3Stats.md) |
| `NascarV2` | 13 | [map/operations/NascarV2.md](map/operations/NascarV2.md) |
| `NascarV3Odds` | 10 | [map/operations/NascarV3Odds.md](map/operations/NascarV3Odds.md) |
| `NbaV3Headshots` | 1 | [map/operations/NbaV3Headshots.md](map/operations/NbaV3Headshots.md) |
| `NbaV3Odds` | 34 | [map/operations/NbaV3Odds.md](map/operations/NbaV3Odds.md) |
| `NbaV3PlayByPlay` | 3 | [map/operations/NbaV3PlayByPlay.md](map/operations/NbaV3PlayByPlay.md) |
| `NbaV3Projections` | 6 | [map/operations/NbaV3Projections.md](map/operations/NbaV3Projections.md) |
| `NbaV3RotoBallerPremiumNews` | 2 | [map/operations/NbaV3RotoBallerPremiumNews.md](map/operations/NbaV3RotoBallerPremiumNews.md) |
| `NbaV3Scores` | 27 | [map/operations/NbaV3Scores.md](map/operations/NbaV3Scores.md) |
| `NbaV3Stats` | 14 | [map/operations/NbaV3Stats.md](map/operations/NbaV3Stats.md) |
| `NflV3Headshots` | 1 | [map/operations/NflV3Headshots.md](map/operations/NflV3Headshots.md) |
| `NflV3Odds` | 34 | [map/operations/NflV3Odds.md](map/operations/NflV3Odds.md) |
| `NflV3PlayByPlay` | 6 | [map/operations/NflV3PlayByPlay.md](map/operations/NflV3PlayByPlay.md) |
| `NflV3Projections` | 13 | [map/operations/NflV3Projections.md](map/operations/NflV3Projections.md) |
| `NflV3RotoBallerPremiumNews` | 3 | [map/operations/NflV3RotoBallerPremiumNews.md](map/operations/NflV3RotoBallerPremiumNews.md) |
| `NflV3Scores` | 44 | [map/operations/NflV3Scores.md](map/operations/NflV3Scores.md) |
| `NflV3Stats` | 34 | [map/operations/NflV3Stats.md](map/operations/NflV3Stats.md) |
| `NhlV3Headshots` | 1 | [map/operations/NhlV3Headshots.md](map/operations/NhlV3Headshots.md) |
| `NhlV3Odds` | 34 | [map/operations/NhlV3Odds.md](map/operations/NhlV3Odds.md) |
| `NhlV3PlayByPlay` | 3 | [map/operations/NhlV3PlayByPlay.md](map/operations/NhlV3PlayByPlay.md) |
| `NhlV3Projections` | 4 | [map/operations/NhlV3Projections.md](map/operations/NhlV3Projections.md) |
| `NhlV3RotoBallerPremiumNews` | 2 | [map/operations/NhlV3RotoBallerPremiumNews.md](map/operations/NhlV3RotoBallerPremiumNews.md) |
| `NhlV3Scores` | 27 | [map/operations/NhlV3Scores.md](map/operations/NhlV3Scores.md) |
| `NhlV3Stats` | 14 | [map/operations/NhlV3Stats.md](map/operations/NhlV3Stats.md) |
| `SoccerV4Headshots` | 1 | [map/operations/SoccerV4Headshots.md](map/operations/SoccerV4Headshots.md) |
| `SoccerV4Odds` | 28 | [map/operations/SoccerV4Odds.md](map/operations/SoccerV4Odds.md) |
| `SoccerV4Projections` | 4 | [map/operations/SoccerV4Projections.md](map/operations/SoccerV4Projections.md) |
| `SoccerV4Scores` | 21 | [map/operations/SoccerV4Scores.md](map/operations/SoccerV4Scores.md) |
| `SoccerV4Stats` | 11 | [map/operations/SoccerV4Stats.md](map/operations/SoccerV4Stats.md) |
| `WnbaV3Scores` | 40 | [map/operations/WnbaV3Scores.md](map/operations/WnbaV3Scores.md) |

---

## Models — where they live, how to build them

**Shapes live only in the source.** Every file under `src/SportsDataIo/Models/`, `src/SportsDataIo/Errors/` and `src/SportsDataIo/Requests/` declares exactly one public type, named after the file, and no two share a name — so a type name *is* its path. Take it from the operation's **Type sources** table, or build it from the kind's directory below. Never grep for a type.

| Group | Count | Directory (file = `<TypeName>.cs`) |
| --- | --- | --- |
| Records (plain `record` data models) | 406 | `src/SportsDataIo/Models/` |
| Enums (`OpenStringEnum<T>` / `OpenIntEnum<T>`) — C# member names + wire values | 5 | `src/SportsDataIo/Models/Enums/` |
| Typed error classes (`: ApiError`, one per Case A operation) | 741 | `src/SportsDataIo/Errors/` |
| Request records (one per operation that takes input; never serialized) | 741 | `src/SportsDataIo/Requests/` — a controller's records sit in a folder named after it (an operation with several tags is filed under the first tag it declares) |

Conventions: records are immutable, `init`-only; `required` properties must be set in the object initializer; `T?` is optional. A field's wire name is its `[JsonPropertyName]` and often differs from the C# name (`AmountInCents` ↔ `amount_in_cents`) — read it off the property, don't derive it. `OneOf`/`AnyOf` unions wrap `Optional<T>` variants — build via static factory or implicit conversion, read via `TryGet…(out …)`; `AllOf` compositions are not unions — every constituent is a `required` property, so set them all, and those constituent properties carry no `[JsonPropertyName]` and have no wire name of their own, because the generated converter flattens each constituent's own fields directly into the one parent JSON object. Enums are **not** C# enums — use the static members, whose names are PascalCase even when the wire value isn't (`CollectionMethod.Invoice`, not `.invoice`); there is no public factory, so resolve a raw value with `TryGetKnownValue` and branch with the generated `Match`, whose `otherwise` arm receives any value the SDK does not declare.

Namespaces by content type (add `using` accordingly):

| Contents | Namespace |
| --- | --- |
| Client & options (root) | `SportsDataIo` |
| Operation controllers (`src/SportsDataIo/Api/`) | `SportsDataIo.Api` |
| Records (`src/SportsDataIo/Models/`) | `SportsDataIo.Models` |
| Enums (`src/SportsDataIo/Models/Enums/`) | `SportsDataIo.Models.Enums` |
| Error classes (`src/SportsDataIo/Errors/`) | `SportsDataIo.Errors` |
| Request records (`src/SportsDataIo/Requests/`) | `SportsDataIo.Requests` — plus `.<Controller>` for a controller's records (an operation with several tags is filed under the first tag it declares) |

---

## Servers & auth

**API key (header `Ocp-Apim-Subscription-Key`).** Set `options.ApiKeyHeader = "<api_key>"`; sent as the `Ocp-Apim-Subscription-Key` request header.

**API key (query `key`).** Set `options.ApiKeyQuery = "<api_key>"`; sent as the `key` query parameter.

Operation blocks name their credential in an **Auth** bullet; an operation whose spec declares no scheme carries no such bullet.

- `AND` — every credential listed must be set for the call to be fully authenticated.
- `OR` — the first credential you set that applies successfully is the one sent, in the order listed.

A credential you never set is skipped rather than throwing, and the request is sent anyway — so an authentication failure can mean no credential was sent rather than a bad one. Under `OR`, if every credential you did set fails to apply, `AuthSchemeException` is thrown.

**Environments.** `options.Environment` selects the target environment (`src/SportsDataIo/Servers/ServerEnvironment.cs`):

| Environment | Value | Hosting |
| --- | --- | --- |
| `ServerEnvironment.Production` *(default)* | `production` | Production server |

**1 server group.** Base-URL templates and override points (`options.Server.…`):

| Group | `Production` base URL | Override point |
| --- | --- | --- |
| `Default` | `https://api.sportsdata.io` | `options.Server.Default.Production.BaseUrl` |

Retry/resilience is configurable via `options.Retry` (`RetryOptions`, backed by Polly).

