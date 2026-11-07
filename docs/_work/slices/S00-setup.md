# S00-setup — Layer projects and composition root
plan_id: 20261107-weather-forecast | wave: 1 | review batch: R1 | depends on: — | security-sensitive: no
context: - | - | - | tests: -
skeleton: 330 chars | critical: 0 chars | TODOs: 0

<!-- context:begin -->
_Setup slice — no use case, edge case, glossary term or test. Creates the Clean Architecture projects used by S01–S08._
<!-- context:end -->

## Scope
Creates `BlazorMAS.Domain`, `BlazorMAS.Application`, `BlazorMAS.Infrastructure`, wires them into `BlazorMAS.slnx` and `Program.cs`. Test projects are created by the first slice that needs them (S01 Application.Tests, S02 Infrastructure.Tests, S03 Domain.Tests, S09 BlazorMAS.Tests).

## Decisions
- Projects live at repo root next to `BlazorMAS/`; `net10.0` class libraries, `Nullable` + `ImplicitUsings` enabled, root namespace = project name.
- References: Application → Domain; Infrastructure → Application, Domain; BlazorMAS → Application, Infrastructure.
- Packages (latest 10.0.x): Application: `Microsoft.Extensions.DependencyInjection.Abstractions`, `Microsoft.Extensions.Logging.Abstractions`; Infrastructure: `Microsoft.Extensions.Http`, `Microsoft.Extensions.Caching.Memory`; Domain: none.
- `Program.cs`: `builder.Services.AddApplication();` and `builder.Services.AddInfrastructure();` directly after `AddInteractiveServerComponents()`.
- `global.json` (new, repo root): `{ "test": { "runner": "Microsoft.Testing.Platform" } }` so `dotnet test BlazorMAS.slnx` runs the MSTest.Sdk projects on the .NET 10 SDK.
- Done when `dotnet build BlazorMAS.slnx` succeeds and the app still runs unchanged.

## Files per Layer
- domain: `BlazorMAS.Domain/BlazorMAS.Domain.csproj` (new)
- application: `BlazorMAS.Application/BlazorMAS.Application.csproj` (new), `BlazorMAS.Application/DependencyInjection.cs` (new)
- infrastructure: `BlazorMAS.Infrastructure/BlazorMAS.Infrastructure.csproj` (new), `BlazorMAS.Infrastructure/DependencyInjection.cs` (new) | migration: none
- ui: `BlazorMAS/BlazorMAS.csproj` (change: project references), `BlazorMAS/Program.cs` (change: AddApplication/AddInfrastructure), `BlazorMAS.slnx` (change: add 3 projects), `global.json` (new)
- tests: none

## Reference
- domain: none | application: none | infrastructure: none | ui: `BlazorMAS/Program.cs`

## Uses
none

## Skeleton (contracts only)
### `BlazorMAS.Application/DependencyInjection.cs` (application)
```csharp
namespace BlazorMAS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) => services;
}
```

### `BlazorMAS.Infrastructure/DependencyInjection.cs` (infrastructure)
```csharp
namespace BlazorMAS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services) => services;
}
```

## Critical code
none
