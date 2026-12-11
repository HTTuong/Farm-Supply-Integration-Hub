# 0002: xUnit v3, Shouldly and coverlet on Microsoft.Testing.Platform

Status: Accepted (M0)

## Context

The project must run for free, including for anyone who forks it for commercial work. FluentAssertions changed to a paid licence for commercial use from version 8. The .NET 10 SDK introduces Microsoft.Testing.Platform (MTP) as the modern test runner, and xUnit v3 version 4 only supports MTP under the .NET 10 SDK.

## Decision

- xUnit v3 as the test framework.
- Shouldly (MIT licence) for assertions instead of FluentAssertions.
- Microsoft.Testing.Platform as the runner (`"test": { "runner": "Microsoft.Testing.Platform" }` in `global.json`).
- coverlet.MTP for coverage (Cobertura format) and Microsoft.Testing.Extensions.TrxReport for TRX test reports, both uploaded as CI artifacts.
- Testcontainers with a real SQL Server for integration tests (added in M1), never an in-memory database provider.

## Consequences

- All test dependencies are open source and free.
- `dotnet test` uses the new MTP command line (`--solution`, `--report-trx`, `--coverlet`).
- An empty test project returns exit code 8 ("zero tests"); CI ignores that code only while projects are still empty.
- Coverage is published but not used as a target number.
