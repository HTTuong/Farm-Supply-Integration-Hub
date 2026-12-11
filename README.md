# Farm Supply Integration Hub

An integration hub between farms (producers) and buyers (dairies, grain buyers, slaughterhouses) built with C#, ASP.NET Core and SQL Server. All data is synthetic and the project is not affiliated with any company.

> Work in progress. Milestone M0 (setup) is done. The full README with architecture, integration flow, concurrency story and real test numbers arrives with milestone M5.

## Requirements

- .NET 10 SDK
- Docker (Docker Desktop on macOS; on Apple Silicon enable Rosetta emulation, because SQL Server has no arm64 image)

## Run locally

```bash
docker compose up -d sql      # SQL Server 2022 on localhost:14333
dotnet build FarmHub.slnx
dotnet test --solution FarmHub.slnx
dotnet run --project src/FarmHub.Api   # http://localhost:5080/health/live, API reference at /scalar
```

## Repository layout

| Path | Purpose |
|---|---|
| `src/FarmHub.Domain` | Entities, value objects and business rules, no framework dependencies |
| `src/FarmHub.Application` | Use cases, validation, interfaces, DTOs |
| `src/FarmHub.Infrastructure` | EF Core, Dapper, outbox, HTTP clients |
| `src/FarmHub.Api` | ASP.NET Core REST API |
| `src/FarmHub.Worker` | Background services: outbox dispatcher and settlement scheduler |
| `tools/FakeBuyerApi` | A fake buyer system used in tests and demos |
| `tests/` | Domain, application, integration and concurrency tests |
| `docs/` | [Learning notes](docs/learning.md), [decisions](docs/decisions/README.md), [findings](docs/findings.md) |

## Licence

MIT
