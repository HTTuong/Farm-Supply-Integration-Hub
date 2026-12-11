# Learning notes: C# and .NET in this repo

These notes follow the milestones. Every concept has a short example taken from this repository and a comparison with TypeScript, Java Spring Boot or NestJS.

## M0: Setup

### Solutions and projects

A `.csproj` file is one compilable unit (one assembly, one `.dll`). It plays the role of `package.json` in a Node package or `pom.xml` in a Maven module. The solution file `FarmHub.slnx` groups the projects, a bit like an npm workspace root or a Maven parent POM, but it does not build anything by itself; it is a list.

```xml
<!-- src/FarmHub.Application/FarmHub.Application.csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="..\FarmHub.Domain\FarmHub.Domain.csproj" />
  </ItemGroup>
</Project>
```

A `ProjectReference` is a compile-time dependency. The compiler refuses a reference cycle, so the layering (Api uses Infrastructure uses Application uses Domain) is enforced by the build, not only by convention. In a NestJS monorepo nothing stops `domain/` from importing `controllers/`; here it does not compile.

The `Sdk` attribute picks a preset: `Microsoft.NET.Sdk` for libraries and tests, `Microsoft.NET.Sdk.Web` for ASP.NET Core apps, `Microsoft.NET.Sdk.Worker` for background services.

### Directory.Build.props and central package management

MSBuild automatically imports `Directory.Build.props` from the folder tree above each project. It is the place for shared settings, similar to a shared `tsconfig.base.json` that every package extends, or a Maven parent POM.

```xml
<!-- Directory.Build.props -->
<Nullable>enable</Nullable>
<TreatWarningsAsErrors>true</TreatWarningsAsErrors>
<AnalysisLevel>latest-recommended</AnalysisLevel>
```

`Directory.Packages.props` holds every NuGet package version once (`ManagePackageVersionsCentrally`). Project files then name packages without versions. It is the same idea as Maven `dependencyManagement` or pnpm catalogs.

### Nullable reference types

With `<Nullable>enable</Nullable>`, `string` means "never null" and `string?` means "may be null", exactly like `strict: true` in TypeScript. The difference: in C# it is a compile-time analysis only. At runtime a `string` can still hold `null` if it came from reflection, JSON or a database, so boundaries (API input, database reads) still validate. Java has no equivalent in the language; it relies on `@Nullable` annotations and tools.

Because `TreatWarningsAsErrors` is on, a nullable warning such as CS8602 ("dereference of a possibly null reference") breaks the build.

### Analyzers and .editorconfig

Roslyn analyzers run inside the compiler. `AnalysisLevel=latest-recommended` turns on the recommended set of CA rules (for example CA2007 about `ConfigureAwait`, CA1707 about underscores in names). `EnforceCodeStyleInBuild` makes the IDE style rules (IDE0005 unused usings, file-scoped namespaces) part of the build. The `.editorconfig` file sets the severity of each rule. It replaces what ESLint plus Prettier do in a TypeScript project, and Checkstyle plus Spotless in Java. `dotnet format --verify-no-changes` is the CI check, like `prettier --check`.

### Minimal hosting and top-level statements

`src/FarmHub.Api/Program.cs` has no `class` and no `Main` method. C# top-level statements generate them. The file reads top to bottom like an Express or Fastify bootstrap:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();   // register services in DI (like NestJS providers)
var app = builder.Build();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.Run();
```

Two phases matter: before `Build()` you register services into the dependency injection container; after `Build()` you configure the HTTP pipeline (middleware and endpoints). Spring Boot hides both phases behind annotations and component scanning; ASP.NET Core makes them explicit code.

`_ => false` is a lambda that ignores its parameter. The underscore is a discard, the same habit as `_` in TypeScript.

### Generic Host and the Worker

`Host.CreateApplicationBuilder(args)` in `src/FarmHub.Worker/Program.cs` creates the same host (configuration, logging, DI) without a web server. Background services plug into it in M2. In Spring terms it is a Spring Boot application with `web-application-type: none`.

### Tests: xUnit v3, Shouldly, WebApplicationFactory

```csharp
public sealed class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Live_ReturnsOk()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync(new Uri("/health/live", UriKind.Relative), TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
```

- `HealthEndpointTests(WebApplicationFactory<Program> factory)` is a **primary constructor** (C# 12). The parameter is in scope in the whole class. TypeScript has the same shorthand with `constructor(private readonly factory: ...)`.
- `IClassFixture<T>` tells xUnit to create one `T` for all tests in the class and inject it. It is the xUnit version of `beforeAll` in Jest or Playwright.
- `WebApplicationFactory<Program>` starts the real API in memory with a test HTTP client. It plays the role of `@SpringBootTest` with `MockMvc`, or `Test.createTestingModule` plus supertest in NestJS.
- `using var` disposes the object at the end of the scope (like Java try-with-resources, or `await using` in modern TypeScript).
- `TestContext.Current.CancellationToken` is cancelled if the test run is aborted or times out. Passing cancellation tokens everywhere is an important .NET habit; more in M1.
- `sealed` forbids inheritance. The analyzers prefer it for classes not designed as base classes, similar to Kotlin's default `final`.

Tests run on **Microsoft.Testing.Platform** (set in `global.json`). With .NET 10 and xUnit v3 the test project is an executable, so a single test project can even be run with `dotnet run`.

### Gotchas met in M0

- A `Microsoft.NET.Sdk.Worker` project still needs the `Microsoft.Extensions.Hosting` package; without it the generated global usings fail with CS0234.
- xUnit v3 (version 4) only runs on Microsoft.Testing.Platform with the .NET 10 SDK. The old VSTest packages (`Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio`, `coverlet.collector`) are replaced by `coverlet.MTP` and `Microsoft.Testing.Extensions.TrxReport`.
- With Microsoft.Testing.Platform, a test project with zero tests exits with code 8. CI ignores code 8 only while some test projects are still empty.
- SQL Server has no arm64 image. On Apple Silicon it runs under Rosetta emulation (`platform: linux/amd64` in `docker-compose.yml`).
