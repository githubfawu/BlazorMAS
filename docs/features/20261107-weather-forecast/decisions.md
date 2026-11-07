---
type: decisions-log
plan_id: 20261107-weather-forecast
feature: Weather Forecast (Wetter-Seite)
status: complete
created: 2026-11-07
updated: 2026-11-07
tags: [feature, blazor]
related: [README.md, architecture.md, obstacles.md, runbook.md, plan.md, requirements.md]
---

# Decisions — Weather Forecast

Feature-scoped decisions and gate outcomes, newest first. Gate text is quoted literally from the
orchestrator's gate log; nothing is expanded beyond it. Open findings are listed verbatim under
[README.md → Open Points](./README.md).

## Log

### 2026-11-07 — Deferred review issues not fixed (source: orchestrator-gate)

**Context:** Medium/low review and security findings accumulated across R1–R4 and the security review.
**Decision:** gate: "skip" — accepted as open points, listed verbatim in [README.md](./README.md).
**Rationale:** No critical/high blocker remained after R1–R3.

### 2026-11-07 — Security review over all slices: accepted without fixes (source: security-reviewer)

**Context:** UC-01 and UC-02 are security-sensitive (user free text and outbound HTTP to Open-Meteo); focus S01, S02, S06, S07.
**Decision:** 0 critical, 1 important (S01-S: no rate limit on outbound Open-Meteo requests), 6 suggestions | gate: "ok" (not fixed).
**Rationale:** Important finding is a provider-throttling risk, not a data-exposure defect; accepted as an open point.

### 2026-11-07 — R4 gate: complexity finding accepted (source: reviewer, orchestrator-gate)

**Context:** Batch R4 (S08-view-forecast-ui, S09-change-location) — Weather page UI.
**Decision:** review: 1 high (R4-01 complexity 6 in Weather.razor LoadWeatherForecastAsync), not fixed | gate: "ok".
**Rationale:** Accepted open point (extract `HandleLoadFailure`), recorded in [README.md](./README.md).

### 2026-11-07 — R3 gate: R3-01 fix cycle (source: reviewer, orchestrator-gate)

**Context:** Batch R3 (S06-forecast-provider, S07-forecast-cache) — WeatherForecast Application + Infrastructure.
**Decision:** review: 1 high (R3-01 complexity), partly fixed (strict cyclomatic count still 6-8) | gate: "fix: R3-01", then "ok".
**Rationale:** `MapForecast` loop body extracted to `MapDailyForecast`, `HasCompleteDailyData` reduced to a generic `IsComplete<T>` check; residual complexity accepted. See [obstacles.md](./obstacles.md).

### 2026-11-07 — Bootstrap Icons loaded from a pinned CDN with SRI (source: human)

**Context:** `BlazorMAS/wwwroot/lib/bootstrap-icons/` contained only an empty `fonts/` folder, contrary to the requirements; slice S08 decision 7 required the human to copy the official release files locally.
**Decision:** `App.razor` loads `bootstrap-icons.min.css` from jsDelivr, pinned to v1.11.3, with a computed SHA-384 `integrity` value and `crossorigin="anonymous"` — overriding slice S08 decision 7. Local `wwwroot/lib/bootstrap-icons/` untouched.
**Rationale:** Human decision; removes the manual asset-copy blocker while keeping the icon set version-pinned and integrity-checked. No new NuGet/npm package.
**Related ADR:** see [README.md](./README.md) — ADR suggested, awaiting confirmation.

### 2026-11-07 — UI uses Domain types directly, no DTO layer (source: planner, slice decisions)

**Context:** Application services return the domain **Location** / **WeatherForecast** (plan S01 decision 3; S06 implementation report: "No DTOs introduced").
**Decision:** `BlazorMAS/Components/_Imports.razor` imports `BlazorMAS.Domain.Locations`, `BlazorMAS.Domain.WeatherForecasts`, `BlazorMAS.Domain.Exceptions` in addition to the Application namespaces.
**Rationale:** Consistent with the existing `ILocationSearchService` signature; no mapping layer for a read-only page. Deviates from the repository instruction's DTO wording — flagged for an ADR.

### 2026-11-07 — R2 gate: auto-pass (source: reviewer, orchestrator-gate)

**Context:** Batch R2 (S03-sunscreen-recommendation, S04-forecast-values, S05-forecast-aggregate) — WeatherForecast domain model.
**Decision:** review: 0 critical/high, 3 medium, 2 low | gate: auto (no critical/high).
**Rationale:** Medium/low findings deferred to the open-points list.

### 2026-11-07 — R1 gate: fix cycle on two high findings (source: reviewer, orchestrator-gate)

**Context:** Batch R1 (S00-setup, S01-search-location, S02-search-location-ui) — layer setup + Location search (UC-01).
**Decision:** review: 2 high (R1-01 complexity, R1-02 missing timeout test) fixed, delta clean | gate: "fix".
**Rationale:** Both high findings fixed before the batch passed. See [obstacles.md](./obstacles.md).

### 2026-11-07 — Microsoft.Testing.Platform runner and test project SDK (source: human, planner)

**Context:** On the .NET 10 SDK, `dotnet test` needs the MTP runner for the MSTest projects.
**Decision:** `global.json` sets `"test": { "runner": "Microsoft.Testing.Platform" }`; test projects use `Microsoft.NET.Sdk` + the MSTest package with `<EnableMSTestRunner>true</EnableMSTestRunner>` instead of `MSTest.Sdk` (plan said MSTest.Sdk).
**Rationale:** Human decision; `MSTest.Sdk` is incompatible with the pinned runner. Consequence: VSTest-only flags (`--nologo`, `--logger "console;verbosity=minimal"`) are rejected — use `dotnet test --solution BlazorMAS.slnx --no-progress`, see [runbook.md](./runbook.md). Recorded as open points R1-05 / R2-04.
**Related ADR:** see [README.md](./README.md) — ADR suggested, awaiting confirmation.

### 2026-11-07 — Open-Meteo as the single weather provider (source: human, requirements)

**Context:** External provider was undecided in requirements' constraints; the plan fixed it.
**Decision:** Open-Meteo Geocoding API + Open-Meteo Forecast API, free and without an API key, reached through typed `HttpClient` via `IHttpClientFactory` with a timeout; units °C and km/h; time zone derived from the Location.
**Rationale:** No key management, no secret storage, all-countries search. GDPR: only search text and coordinates leave the system, nothing personal is stored.
**Related ADR:** see [README.md](./README.md) — ADR suggested, awaiting confirmation.

### 2026-11-07 — Project names for the Clean Architecture layers (source: planner)

**Context:** Repository instructions name the projects `MAS_BlazorWebApp.*`; the on-disk solution is `BlazorMAS.slnx`.
**Decision:** `BlazorMAS.Domain`, `BlazorMAS.Application`, `BlazorMAS.Infrastructure`, plus `BlazorMAS.Domain.Tests`, `BlazorMAS.Application.Tests`, `BlazorMAS.Infrastructure.Tests`, `BlazorMAS.Tests` (bUnit); namespaces follow folders (`*.Locations`, `*.WeatherForecasts`, `*.Exceptions`, `Infrastructure.OpenMeteo`).
**Rationale:** Consistency with the existing on-disk solution over the instruction file's naming.

### 2026-11-07 — Plan approved: 10 vertical slices in 7 waves (source: human, planner)

**Context:** Feature decomposed from UC-01…UC-04 and EC-01a…EC-04c.
**Decision:** S00-setup → S01/S03 → S02/S04 → S05 → S06 → S07/S08 → S09; review batches R1–R4 plus one security review over all slices. All 21 derived test names assigned exactly once. No ORM, no migrations (requirements: no database).
**Rationale:** Each slice spans Domain → Application → Infrastructure → UI → Tests and stays within the plan's size limits. See [plan.md](./plan.md).
