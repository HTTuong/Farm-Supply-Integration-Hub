# 0001: Four layers with plain handler classes, no MediatR

Status: Accepted (M0)

## Context

The hub has real business rules (pricing, settlement, corrections) and several technical concerns (SQL Server, outbound HTTP, background jobs). The rules must be unit-testable without a database or a web server, and a reviewer should find each use case quickly.

## Decision

Split the code into four projects with compile-time references pointing inwards:

| Project | Holds | Depends on |
|---|---|---|
| FarmHub.Domain | Entities, value objects, domain rules and errors | nothing |
| FarmHub.Application | Use case handlers, validators, DTOs, interfaces for repositories and external clients | Domain |
| FarmHub.Infrastructure | EF Core, Dapper, outbox, HTTP clients, clock | Application |
| FarmHub.Api and FarmHub.Worker | HTTP endpoints, middleware, hosted services, composition root | Infrastructure |

Each use case is one plain class (for example a handler with a `HandleAsync` method) registered in the built-in DI container and called directly from a controller or a background service. No mediator library.

## Consequences

- The Domain project has no package references, so domain tests run in milliseconds.
- A reference cycle is a compile error, so the direction of dependencies cannot drift.
- Calls are explicit: "Go to definition" on a controller lands on the handler. MediatR would add indirection, a pipeline concept to learn, and since 2025 a commercial licence for new versions.
- Cross-cutting behaviour (logging, validation, transactions) is done with ASP.NET Core middleware, filters and small decorators instead of mediator pipeline behaviours.

Mapping for readers from other stacks: Domain and Application are what NestJS keeps in providers and plain classes, or what Spring keeps in `@Service` classes and the domain model; Infrastructure is the Spring Data or TypeORM layer; Api is the controller layer with its guards, interceptors and exception filters.
