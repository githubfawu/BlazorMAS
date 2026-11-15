---
type: feature-readme
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: complete
created: 2026-11-07
updated: 2026-11-15
tags: [feature, blazor, weather-forecast, location]
related: [architecture.md, decisions.md, runbook.md, requirements.md, plan.md]
---

# Weather Forecast (Wetter-Seite)

The Weather page (`BlazorMAS/Components/Pages/Weather.razor`) replaces the template's random data with a real
forecast from Open-Meteo. The user searches a `Location` by place name or postal code (any country), selects one,
and the page shows the `WeatherForecast` for that `Location`: current conditions plus 5 `DailyForecast`s
(today + next 4 days, calendar days in the `Location`'s time zone). UI texts are German; code and identifiers
are English. No database, no persistence, no authentication.

## Use Cases
| ID | Use Case | What the system does |
|----|----------|----------------------|
| UC-01 | SearchLocation | Debounced search-as-you-type (min. 2 characters) against the Open-Meteo Geocoding API; result list shows name, region and country per `Location` |
| UC-02 | ViewForecast | Loads the `WeatherForecast` for the selected `Location` (server-side `IMemoryCache`, ~10 min per `Location`); today shows `CurrentConditions` plus min/max `Temperature`, `CloudCover` icon + label, wind peak and gust peak in km/h, `UvIndex` with `SunscreenRecommendation`; the next 4 days the same without current temperature |
| UC-03 | ChangeLocation | Selecting a different `Location` replaces the displayed data; latest selection wins (stale responses discarded); on failure the error is shown and the previous data stays |
| UC-04 | ShowSunscreenRecommendation | Maps the daily `UvIndex` to a WHO `UvRiskLevel` (Low 0–2, Moderate 3–5, High 6–7, VeryHigh 8–10, Extreme 11+) and shows the matching German `SunscreenRecommendation` |

Edge cases EC-01a–d, EC-02a–d, EC-03a–b, EC-04a–c are covered as derived in [requirements.md](./requirements.md).

## Test Results
Source: `docs/_work/reports/full-unit-tester.md` (2026-11-15, `dotnet test BlazorMAS.slnx`). Build: 0 errors / 0 warnings (gate log).

| Test Project | Total | Passed | Failed | Skipped |
|--------------|-------|--------|--------|---------|
| `BlazorMAS.Domain.Tests` | 35 | 35 | 0 | 0 |
| `BlazorMAS.Application.Tests` | 4 | 4 | 0 | 0 |
| `BlazorMAS.Infrastructure.Tests` | 11 | 11 | 0 | 0 |
| `BlazorMAS.Tests` | 3 | 3 | 0 | 0 |
| **Total** | **53** | **53** | **0** | **0** |

## Documentation
- [Architecture](./architecture.md) — Key Domain Entities, components, dependency rules
- [Decisions](./decisions.md) — plan approval, review batches R1–R4, Phase 5 security review
- [Runbook](./runbook.md) — manual step: Bootstrap Icons assets (R4-07)
- [Requirements](./requirements.md) — archived from `docs/_work/` on 2026-11-15
- [Plan](./plan.md) — archived from `docs/_work/` on 2026-11-15

## Open Points
Verbatim from `docs/_work/reports/gate-log.md` (2026-11-15): skipped deferred issues and accepted open findings.

### Accepted open (high)
- R1-03 S02 ui LocationSearch.razor: OnSearchInputAsync complexity above limit (suggest StartNewSearch helper; stale check inside ApplyResults/ApplyUnavailable)
- R3-01 S06 tests: EC-02a lacks timeout + invalid-response cases
- R4-01 S09 tests: UC-03 test does not test a location change after a first forecast

### Security suggestions
- S-01 Location.cs: NaN passes range checks (use double.IsFinite)
- S-02 OpenMeteoLocationProvider logs provider result.Name (log index instead)
- S-03 OpenMeteoLocationProvider: MAX_RESULTS not enforced (Take)
- S-04 LocationSearch input lacks maxlength
- S-05 HTTP-client logging relies on default URI query redaction (.NET 9+), document it

### R1
- R1-05 inline error text const; R1-06 no URL-escape/HTTPS test; R1-07 no timeout/invalid-JSON tests; R1-08 duplicate Using item in Application.Tests csproj; R1-09 "Suche…" shown for too-short input

### R2
- R2-01 DailyForecast ctor has 7 params; R2-02 missing tests min>max/day count/consecutive dates; R2-03 rounding boundaries untested; R2-04 NaN/inf UvIndex untested; R2-05 no WindSpeedTests; R2-06 null entry in daily list -> NullReferenceException; R2-07 Temperature XML param name mismatch; R2-08 WindSpeed accepts +inf; R2-09 DateTime.Today in DailyForecastTests

### R3
- R3-02 cache hit may return another requester's Location; R3-03 MemoryCache has no SizeLimit; R3-04 request URI not asserted; R3-05 "exceptions never cached" untested; R3-06 inline format literals; R3-07 daily-array validation runs per day; R3-08 "SECURITY: review required" marker left in CachingWeatherForecastProvider; R3-09 no response size limit

### R4
- R4-02 stale-result guards in Weather.razor unreachable in tests; R4-03 UV index shown unrounded; R4-04 LoadWeatherForecastAsync borderline complexity; R4-05 "Heute" header depends on CurrentConditions; R4-06 test context disposed twice / SelectLocation drops task
- R4-07 HUMAN ACTION: copy bootstrap-icons (css + fonts/*.woff2/.woff) into BlazorMAS/wwwroot/lib/bootstrap-icons/ or cloud-cover icons will not render
