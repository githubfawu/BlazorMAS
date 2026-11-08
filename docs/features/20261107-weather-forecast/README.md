---
type: feature-readme
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: complete
created: 2026-11-08
updated: 2026-11-08
tags: [feature, blazor, weather]
related: [architecture.md, decisions.md, obstacles.md, runbook.md, requirements.md, plan.md]
---

# Weather Forecast (Wetter-Seite)

The Weather page (`BlazorMAS/Components/Pages/Weather.razor`) replaces the template's random data. An anonymous user searches a Location by place name or postal code (any country), selects it and sees a WeatherForecast: 5 DailyForecast cards (today plus 4 days). Data comes from the Open-Meteo Geocoding and Forecast APIs. UI language is German, code and docs are English.

Links: [Requirements](./requirements.md) · [Plan](./plan.md) · [Architecture](./architecture.md) · [Decisions](./decisions.md) · [Obstacles](./obstacles.md) · [Runbook](./runbook.md) · [ADR 0001](../../adr/0001-ui-may-use-domain-value-objects-and-exceptions.md)

## Use Cases

| ID | Use case | Slices |
|----|----------|--------|
| UC-01 | SearchLocation — debounced search as you type, minimum 2 characters, result list with name, region, country | S01, S02 |
| UC-02 | ViewForecast — current temperature (today only), min/max, CloudCover with CloudCoverLevel icon and label, wind peak and gust peak in km/h, UvIndex; cached about 10 minutes per Location | S04–S08 |
| UC-03 | ChangeLocation — latest selection wins, stale response discarded, previous data kept on load error | S09 |
| UC-04 | ShowSunscreenRecommendation — UvIndex mapped to UvRiskLevel (WHO scale) with German SunscreenRecommendation | S03 (shown in S08) |

Edge cases EC-01a–d, EC-02a–d, EC-03a–b, EC-04a–c are listed in [requirements.md](./requirements.md); coverage per slice is in [plan.md](./plan.md#coverage).

## Test Results

Source: `docs/_work/reports/full-unit-tester.md` (per-project `dotnet test`, Microsoft.Testing.Platform).

| Project | Total | Passed | Failed | Skipped |
|---------|-------|--------|--------|---------|
| BlazorMAS.Domain.Tests | 30 | 30 | 0 | 0 |
| BlazorMAS.Application.Tests | 8 | 8 | 0 | 0 |
| BlazorMAS.Infrastructure.Tests | 24 | 24 | 0 | 0 |
| BlazorMAS.Tests (bUnit) | 3 | 3 | 0 | 0 |
| **Total** | **65** | **65** | **0** | **0** |

Build: 0 errors, 0 warnings.

## Manual Prerequisite

Bootstrap Icons files are missing from the repository; icons do not render until they are copied in. See [runbook.md](./runbook.md).

## Open Points

Decided at the "skip" gate; listed verbatim from the orchestrator.

- R1-01 resolved by ADR (no code change) — [ADR 0001](../../adr/0001-ui-may-use-domain-value-objects-and-exceptions.md).
- Accepted open finding 01-S (important): no global rate limiter on outbound Open-Meteo HTTP clients (`BlazorMAS.Infrastructure/DependencyInjection.cs:23-33`).
- Skipped deferred issues:
  - R1-02: `LocationSearch.OnSearchInputAsync` complexity 6.
  - R1-03/04-S: geocoding result without coordinates becomes 0/0.
  - R1-04: `MIN_SEARCH_LENGTH` duplicates `LocationQuery.MIN_LENGTH`.
  - R1-05/R2-08: test projects use `Microsoft.NET.Sdk` + MSTest package instead of `MSTest.Sdk`; required by Microsoft.Testing.Platform in `global.json`.
  - R2-01/02/03: magic numbers/strings in `UvIndex`, `CloudCover`, `SunscreenRecommendation`.
  - R2-04: `DailyForecast` 7-parameter constructor.
  - R2-05: untested `DailyForecast`/`WeatherForecast` invariants.
  - R2-06: `WindSpeed` accepts +Infinity.
  - R2-07: `Temperature` accepts NaN.
  - R2-09: `SunscreenRecommendation` `_ => null`.
  - R3-02: `WeatherForecastService` untested.
  - R3-03: no test that failures are not cached.
  - R3-04: cache key ignores TimeZone.
  - R3-05: cancellation test mislabelled EC-02a.
  - R3-06: missing XML docs on public constants.
  - R3-07: incomplete-response exceptions not logged.
  - 02-S: no `MaxResponseContentBufferSize` cap.
  - 03-S: memory cache has no `SizeLimit`.
  - 05-S: search text logging risk if `DisableUriRedaction` enabled.
  - 06-S: anonymous page undocumented.
  - 07-S: no `ErrorBoundary`.
  - R4-01: no EC-02b UI test.
  - R4-02: EC-03b test does not check German error text.
  - R4-03: "Heute" derived from `CurrentConditions`.
  - R4-04: `CloudCoverLevel` switch default branch.
  - R4-05: `Dispose` does not clear `_loadCts`.

Remember to review and commit the changes manually.
