# SpiedoBresciano API

Minimal API (.NET 9) modular architecture for two bounded contexts: Macelleria and Trattoria. Based on a custom template with module discovery, OpenAPI, and optional OpenTelemetry.

## Solution structure (logical)

```text
90\ (Presentation)
    ├─ SpiedoBresciano            # REST host (Minimal API)
    └─ SpiedoBresciano.Tests      # Smoke tests
80\ (Infrastructure)
    └─ SpiedoBresciano.Infrastructure
50 Module\
    ├─ Macelleria\ Facade, Domain, SharedKernel, ReadModel, Infrastructure, Tests
    └─ Trattoria\  Facade, Domain, SharedKernel, ReadModel, Infrastructure, Tests
30 Shared\
    └─ SpiedoBresciano.Shared
```powershell

Physical folders exist only for Macelleria and Trattoria modules (as required by the template guidance).

## What’s implemented now

- Minimal API host with module discovery via `IModule`
- Modules: OpenApi, Status (/healthz, /ready), CORS, Caching (FusionCache), Authentication (disabled), OpenTelemetry (disabled)
- Bounded contexts: Macelleria and Trattoria expose Facade-only endpoints
- NetArchTest architectural tests ensuring module isolation

Endpoints exposed (v1):
- GET `/v1/macelleria` → 204 No Content
- GET `/v1/trattoria` → 204 No Content
- GET `/healthz` and `/ready` → 200 OK

API docs:
- OpenAPI JSON: `/openapi/v1.json`
- Scalar UI: `/scalar`

## How to run (PowerShell)

```
dotnet restore .\SpiedoBresciano.sln
dotnet build .\SpiedoBresciano.sln -c Debug
dotnet run --project .\src\SpiedoBresciano\SpiedoBresciano.csproj
```

Then open:
- <http://localhost:5099/openapi/v1.json>
- <http://localhost:5099/scalar>
- <http://localhost:5099/v1/macelleria>
- <http://localhost:5099/v1/trattoria>

To change the port, pass `--urls` when running or set `ASPNETCORE_URLS`.

## Tests

```powershell
dotnet test .\SpiedoBresciano.sln -c Debug
```

Both architecture test suites pass and validate that modules do not reference each other and the REST layer depends only on Facades.

## Observability

OpenTelemetry module is scaffolded but disabled by default. To enable Azure Monitor export, set `ConnectionStrings:applicationInsights` in `src/SpiedoBresciano/appsettings.json` and flip `IsEnabled` to `true` in `OpenTelemetryModule`.

## Notes

- REST project references only Facade projects of each module, as per template guidance.
- No domain entities/repositories implemented yet; this is the structural baseline.
