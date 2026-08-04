# sportsdata

[![Built with APIMatic][apimatic-badge]][apimatic-url] [![License: MIT][license-badge]][license-url]

The sportsdata SDK for .NET provides access to the sportsdata REST APIs from .NET applications.

CBB API - OpenAPI 3.1 Specification, CFB API - OpenAPI 3.1 Specification, CWBB API - OpenAPI 3.1 Specification, GOLF API - OpenAPI 3.1 Specification, MLB API - OpenAPI 3.1 Specification, MMA API - OpenAPI 3.1 Specification, NASCAR API - OpenAPI 3.1 Specification, NBA API - OpenAPI 3.1 Specification, NFL API - OpenAPI 3.1 Specification, NHL API - OpenAPI 3.1 Specification, SOCCER API - OpenAPI 3.1 Specification, WNBA API - OpenAPI 3.1 Specification

---

## Installation

Add the .NET SDK as a project reference into your solution:

```bash
dotnet add reference <path-to-sdk>/Sportsdata.csproj
```

---

## Quick Start

### Dependency Injection

Register the client with `IServiceCollection` and resolve it from the container. The `HttpClient` is managed by `IHttpClientFactory`. Configure the client's behavior through [SportsdataClientOptions](SportsdataClientOptions.cs).

```csharp
services.AddSportsdataClient(options =>
    {
        options.ApiKeyHeader = "YOUR_API_KEY";
        options.ApiKeyQuery = "YOUR_API_KEY";
        options.Environment = ServerEnvironment.Production;
        // TODO: configure more client options here
    });
```

### Direct Instantiation

Create the client by passing an `HttpClient` you manage yourself. Configure the client's behavior through [SportsdataClientOptions](SportsdataClientOptions.cs).

```csharp
var httpClient = new HttpClient();
// TODO: configure more client options here
var options =
    new SportsdataClientOptions
    {
        ApiKeyHeader = "YOUR_API_KEY",
        ApiKeyQuery = "YOUR_API_KEY",
        Environment = ServerEnvironment.Production,
    };
var client = new SportsdataClient(httpClient, options);
```

---

## Usage

For code examples and error responses, see [API Reference](api-reference.md).

## Best Practices

> [!TIP]
> Use a **single `SportsdataClient` instance** for the lifetime of your application and
> reuse it across all requests. Creating a new instance per request might exhaust the
> connection pool.

## License

This SDK is distributed under the [MIT License](LICENSE).

---

## Support

Refer to the [API reference](api-reference.md) for detailed information on available operations with code samples.

---

[license-url]: LICENSE
[license-badge]: https://img.shields.io/badge/License-MIT-blue.svg
[apimatic-url]: https://www.apimatic.io
[apimatic-badge]: https://www.apimatic.io/hubfs/Built-with-APIMatic-badge.svg
