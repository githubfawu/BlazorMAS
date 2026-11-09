---
type: feature-readme
plan_id: 20261107-weather-forecast
pbi: ""
feature: Weather Forecast (Wetter-Seite)
status: complete
created: 2026-11-09
updated: 2026-11-09
tags: [feature, blazor]
related: [architecture.md, decisions.md, requirements.md, plan.md]
---

# Weather Forecast (Wetter-Seite)

The Weather page replaces the template's random data with a real forecast. An anonymous user
searches a `Location` by place name or postal code (`LocationQuery`) via the Open-Meteo geocoding
provider, selects one, and the page loads the `WeatherForecast` for that `Location` — current
conditions plus five `DailyForecast` entries (today + next 4 days) — showing `Temperature` in °C,
`CloudCover` with a `CloudCoverLevel` icon and German label, `WindSpeed` peak and gust peak in km/h,
and the `UvIndex` with a matching `SunscreenRecommendation`. A short server-side cache (about 10
minutes per `Location`) avoids repeated provider calls. UI texts are in German.

## Scope

- **In scope:** `Location` search (UC-01), `WeatherForecast` display (UC-02), `Location` change with
  latest-selection-wins (UC-03), `SunscreenRecommendation` from `UvRiskLevel` (UC-04); Open-Meteo
  geocoding + forecast providers; `IMemoryCache` (10 min) per `Location`.
- **Out of scope:** hourly forecast; Fahrenheit/unit switching; favorites / multiple locations;
  browser geolocation; weather warnings, precipitation details, maps; multi-language UI; persisting
  the last selected `Location`; authentication, user accounts, database.

## Use Cases

| ID | Name | Summary |
|----|------|---------|
| UC-01 | SearchLocation | Debounced search-as-you-type (min 2 chars) returns matching `Location`s with region and country. |
| UC-02 | ViewForecast | Loads the `WeatherForecast` for the selected `Location` and shows 5 day cards (today + 4). |
| UC-03 | ChangeLocation | Selecting a new `Location` loads its `WeatherForecast` and replaces the displayed data. |
| UC-04 | ShowSunscreenRecommendation | Maps each day's `UvIndex` to a `UvRiskLevel` (WHO scale) and shows a German `SunscreenRecommendation`. |

## Edge Cases

| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Query shorter than 2 characters | No provider call, no result list |
| EC-01b | UC-01 | Provider returns no match | German hint "Kein Ort gefunden" |
| EC-01c | UC-01 | Provider unreachable / timeout / error | Throw `WeatherProviderUnavailableException`; UI shows understandable German error |
| EC-01d | UC-01 | Same place name exists several times | Result list shows region and country to disambiguate |
| EC-02a | UC-02 | Provider unreachable / timeout / error | Throw `WeatherProviderUnavailableException`; UI shows understandable German error |
| EC-02b | UC-02 | UV index missing in provider response | Day shows "keine Angabe" and no sunscreen recommendation |
| EC-02c | UC-02 | Same `Location` requested again within cache window | Served from cache, no provider call |
| EC-02d | UC-02 | Cache entry older than the cache window | Data reloaded from provider |
| EC-03a | UC-03 | `Location` changed again before previous load finished | Stale response discarded, latest selection wins |
| EC-03b | UC-03 | Loading new `Location` fails | Error shown, previously displayed data stays |
| EC-04a | UC-04 | UV index exactly at 2/3, 5/6, 7/8, 10/11 | Upper-class boundary belongs to the higher level (3 = Moderate, 6 = High, 8 = VeryHigh, 11 = Extreme) |
| EC-04b | UC-04 | UV index unknown | No recommendation |
| EC-04c | UC-04 | UV index negative | Throw `ArgumentOutOfRangeException` |

## Test Results

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| 49 | 49 | 0 | 0 |

Source: `docs/_work/reports/full-unit-tester.md` (Phase 5 full run, 2026-11-09). Build: 0 errors,
0 warnings across all 8 projects.

## Open Points

Accepted, not fixed — listed verbatim from the orchestrator's `open_points` input.

- R1-01 EC-01c timeout/malformed-JSON tests missing (S02 tests)
- R1-02 OpenMeteoLocationProvider.FindLocationsAsync complexity ~10
- R3-01 OpenMeteoWeatherForecastProvider.MapForecast complexity ~13
- R4-01 Bootstrap Icons files missing in BlazorMAS/wwwroot/lib/bootstrap-icons/ (human must copy bootstrap-icons.min.css + fonts/*.woff2/.woff); icons don't render until then
- R4-02 EC-03b 'keeps previous data' assertion always passes; WeatherPageTests.cs was edited by the user afterwards
- SEC-S01 WeatherForecastService logs location name at Information
- SEC-S02/SEC-S03 provider exception filters miss InvalidOperationException/NotSupportedException (could end the Blazor circuit)
- Decisions: R1-03/R4-06 UI imports Domain namespaces (ADR or DTOs); R2-05 DailyForecast 7 ctor params

Skipped deferred issues (36 medium/low findings, gate: "skip"): R1-04, R1-05, R1-06, R1-07, R1-08;
R2-01, R2-02, R2-03, R2-04, R2-06, R2-07, R2-08; R3-02, R3-03, R3-04, R3-05, R3-06, R3-07, R3-08;
R4-03, R4-04, R4-05, R4-07, R4-08; SEC-S04, SEC-S05, SEC-S06, SEC-S07, SEC-S08, SEC-S09, SEC-S10.
Themes: domain invariants/equality (NaN, read-only list, Date identity), provider logging/messages,
cache key (TimeZone), response size/rate/cache limits, UI text constants and heading structure,
missing tests for edge paths (rounding, NaN, invariants, service, UI EC-02a/b, stale loads).

## Related

- [Architecture](./architecture.md)
- [Decisions](./decisions.md)
- [Requirements (archived)](./requirements.md)
- [Plan (archived)](./plan.md)
