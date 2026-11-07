# Copilot Instructions — MAS_BlazorWebApp

This repository contains a single Blazor Web App solution (`MAS_BlazorWebApp.slnx`) targeting **.NET 10**.

Specific instruction files (`.instructions.md`) in `.github/instructions/` are automatically applied based on file type and path. Read those for the **detailed coding rules**. This file defines only the **global workspace context**.

## Instruction Scope & Priority
- Applies to all files in this repository
- If instructions conflict with general .NET / Blazor best practices, **follow this file**
- Prefer consistency with existing solution patterns over idealized examples

## Architecture (Clean Architecture — target layout)
The solution currently consists of the UI project only. New features introduce the remaining layers as needed:

| Project | Layer | Responsibility | May reference |
|---------|-------|----------------|---------------|
| `MAS_BlazorWebApp.Domain` | Domain | Entities, value objects, enums, domain exceptions — no framework dependencies | — |
| `MAS_BlazorWebApp.Application` | Application | Use cases / services, DTOs, interfaces (`IAppDbContext`, repositories), validation | Domain |
| `MAS_BlazorWebApp.Infrastructure` | Infrastructure | EF Core `DbContext` (SQLite), migrations, external services, DI extension `AddInfrastructure()` | Application, Domain |
| `MAS_BlazorWebApp` | UI (Blazor) | Razor components, pages, layout, `Program.cs` composition root | Application, Infrastructure (DI only) |
| `MAS_BlazorWebApp.*.Tests` | Tests | MSTest unit tests per layer | Layer under test |

- Inner layers never reference outer layers.
- Components call Application services via DI — never `DbContext` directly.

## Tech Stack
- **Runtime:** .NET 10, C# 14, `Nullable` + `ImplicitUsings` enabled
- **UI:** Blazor Web App, Interactive Server render mode (`AddInteractiveServerComponents`), Bootstrap (template default)
- **ORM:** Entity Framework Core with **SQLite** (`Microsoft.EntityFrameworkCore.Sqlite`)
- **Logging:** `Microsoft.Extensions.Logging` (`ILogger<T>`)
- **Testing:** **MSTest** (`MSTest.Sdk` / `Microsoft.VisualStudio.TestTools.UnitTesting`); bUnit optional for component tests

## Database Migrations
- Migrations live in `MAS_BlazorWebApp.Infrastructure` (`Persistence/Migrations`)
- Add: `dotnet ef migrations add <Name> --project MAS_BlazorWebApp.Infrastructure --startup-project MAS_BlazorWebApp`
- Apply locally: `dotnet ef database update --project MAS_BlazorWebApp.Infrastructure --startup-project MAS_BlazorWebApp`
- SQLite connection string key: `ConnectionStrings:DefaultConnection` in `appsettings.json`

## NuGet Package Policy
- `Microsoft.*`, `System.*`, `MSTest.*` and `bunit` may be used freely.
- Other packages require justification by the user before being added.
- Prefer built-in .NET / ASP.NET Core APIs over new external dependencies.

## Documentation Structure
Code shows *how*; `docs/` records *why*. See [docs/README.md](../docs/README.md).
- `docs/_work/` — gitignored, ephemeral orchestrator files (`requirements.md`, `plan.md`)
- `docs/features/{plan_id}-{feature-slug}/` — permanent per-feature docs built by `documenter-blazor` (see the [feature-documentation](skills/feature-documentation/SKILL.md) skill)
- `docs/adr/NNNN-{title}.md` — immutable Architecture Decision Records, created only with human confirmation

## Build & Test
- **Build:** `dotnet build MAS_BlazorWebApp.slnx`
- **Test:** `dotnet test MAS_BlazorWebApp.slnx`
- **Run:** `dotnet run --project MAS_BlazorWebApp`
