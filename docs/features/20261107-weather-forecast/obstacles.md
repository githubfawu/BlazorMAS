---
type: obstacles-log
plan_id: 20261107-weather-forecast
feature: Weather Forecast (Wetter-Seite)
status: complete
created: 2026-11-07
updated: 2026-11-07
tags: [feature, blazor]
related: [README.md, decisions.md, architecture.md, runbook.md, plan.md]
---

# Obstacles — Weather Forecast

Real blockers hit and overcome during implementation, one line root cause + resolution each. Newest first.

## Log

### 2026-11-07 — R3 fix cycle: complexity in the Open-Meteo forecast mapping (R3-01)

**Root cause:** `OpenMeteoWeatherForecastProvider.MapForecast` / `HasCompleteDailyData` exceeded the complexity limit (review high finding, gate "fix: R3-01").
**Resolution:** Loop body extracted into `MapDailyForecast`, completeness checks collapsed into a generic `IsComplete<T>`; `uv_index_max` keeps its own check so individual nulls stay allowed (EC-02b). Gate then "ok"; strict cyclomatic count still 6–8, accepted as an open point.

### 2026-11-07 — S08 blocked: Bootstrap Icons assets missing from wwwroot

**Root cause:** `BlazorMAS/wwwroot/lib/bootstrap-icons/` contained only an empty `fonts/` folder, contrary to the requirement's assumption; slice S08 decision 7 depended on a manual copy from the official release.
**Resolution:** Human decision — load the pinned v1.11.3 stylesheet from jsDelivr with a computed SHA-384 SRI hash and `crossorigin="anonymous"` in `App.razor`; local folder untouched. See [decisions.md](./decisions.md).

### 2026-11-07 — `dotnet test` executed zero tests with VSTest flags

**Root cause:** `global.json` pins the Microsoft.Testing.Platform runner; the VSTest-only flags `-v q --logger "console;verbosity=minimal"` are rejected by MTP (exit code 5, "no tests executed").
**Resolution:** Use `dotnet test --solution BlazorMAS.slnx --no-progress`; documented in [runbook.md](./runbook.md). Test projects also needed `<OutputType>Exe</OutputType>` + `<EnableMSTestRunner>true</EnableMSTestRunner>`.

### 2026-11-07 — R1 fix cycle: complexity and missing timeout test (R1-01, R1-02)

**Root cause:** Review batch R1 found a complexity issue and a missing timeout test in the Location-search slices; gate "fix".
**Resolution:** Both high findings fixed, delta review clean; batch passed.
