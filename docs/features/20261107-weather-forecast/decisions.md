---
type: decisions-log
plan_id: 20261107-weather-forecast
pbi: ""
feature: Weather Forecast
status: complete
created: 2026-11-10
updated: 2026-11-10
tags: [decisions, blazor, weather]
related: [README.md, architecture.md, requirements.md, plan.md]
---

# Decisions Log

## 2026-11-10 — Project Names (on-disk solution `BlazorMAS.slnx`)

**Context:** The project names on disk are `BlazorMAS.*` (not `MAS_BlazorWebApp.*`).

**Decision:** Use the on-disk project names `BlazorMAS.*` for the solution.

**Rationale:** The project names on disk are `BlazorMAS.*` and not `MAS_BlazorWebApp.*`.

## 2026-11-10 — UI may use Domain value objects and exceptions directly

**Context:** Code review R1-02 (batch R1: S00–S02) found that the Blazor UI imports `BlazorMAS.Domain.Locations` (`_Imports.razor`) and `BlazorMAS.Domain.Exceptions` (`LocationSearch.razor`). The generic layer rule says the UI references Application only. The plan prescribes this usage (S01 decision 3: "no DTOs"; S02 `_Imports.razor` change).

**Decision:** Immutable Domain value objects (`Location`) and domain exceptions (`WeatherProviderUnavailableException`) may be used directly by UI components. No Application DTOs or Application-level exceptions are introduced for the weather feature. The UI still never references Infrastructure types (DI composition only) and never mutates Domain state.

**Rationale:** Fewer mapping classes (KISS); later slices (S05 `WeatherForecast`, S08) may render Domain types the same way.

**Related ADR:** [0001-ui-uses-domain-value-objects.md](../../adr/0001-ui-uses-domain-value-objects.md)

## 2026-11-10 — Bootstrap Icons missing

**Context:** `BlazorMAS/wwwroot/lib/bootstrap-icons/` contains only an empty `fonts/` folder, contrary to the requirements. Before S08, copy `bootstrap-icons.min.css` (into `lib/bootstrap-icons/`) and `bootstrap-icons.woff2`/`.woff` (into `lib/bootstrap-icons/fonts/`) from the official Bootstrap Icons release (MIT, no npm/NuGet).

**Decision:** Download Bootstrap Icons from the official v1.11.3 release (MIT) before S08.

**Rationale:** Bootstrap Icons are required for the UI.

## 2026-11-10 — Context script missing

**Context:** `.github/scripts/Expand-SliceContext.ps1` does not exist. The `<!-- context:begin -->` blocks were written by the planner, copied word for word from `requirements.md`. Rerun the script once it exists.

**Decision:** Rerun the script once it exists.

**Rationale:** The script is required for the context expansion.

## 2026-11-10 — `global.json` (S00) sets the `Microsoft.Testing.Platform` test runner

**Context:** `global.json` (S00) sets the `Microsoft.Testing.Platform` test runner, which MSTest.Sdk projects need for `dotnet test` on the .NET 10 SDK.

**Decision:** Use the `Microsoft.Testing.Platform` test runner for `dotnet test` on the .NET 10 SDK.

**Rationale:** The test runner is required for the .NET 10 SDK.

## Related Documentation

- [README](./README.md)
- [Architecture](./architecture.md)
- [Obstacles](./obstacles.md)
- [Requirements](./requirements.md)
- [Plan](./plan.md)
