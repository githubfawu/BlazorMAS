---
type: feature-readme
plan_id: 20261107-weather-forecast
feature: Weather Forecast (Wetter-Seite)
status: complete
created: 2026-11-07
updated: 2026-11-07
tags: [feature, blazor]
related: [architecture.md, decisions.md, requirements.md, plan.md, obstacles.md, runbook.md]
---

# Weather Forecast (Wetter-Seite)

Replaces the random template data on the Weather page with a real forecast: an anonymous user
searches for a **Location** by place name or postal code, selects one, and the page shows the
**WeatherForecast** for it — **CurrentConditions** plus five **DailyForecast**s (today + next 4
calendar days in the Location's time zone) with min/max **Temperature**, **CloudCover** icon and
German label, wind peak and gust peak as **WindSpeed**, and the daily **UvIndex** with its
**UvRiskLevel** and German **SunscreenRecommendation**. UI language German; no authentication,
no persistence — the page always starts without a Location.

- Requirements: [requirements.md](./requirements.md) (archived)
- Plan: [plan.md](./plan.md) (archived, 10 slices S00–S09 in 7 waves)
- Architecture: [architecture.md](./architecture.md)
- Decisions: [decisions.md](./decisions.md) · Obstacles: [obstacles.md](./obstacles.md) · Runbook: [runbook.md](./runbook.md)

## Use Cases Delivered

| ID | Use case | Status |
|----|----------|--------|
| UC-01 | SearchLocation — search-as-you-type (debounce, ≥2 chars) over the Open-Meteo geocoding provider; results show name, region and country to disambiguate (EC-01d); "Kein Ort gefunden" on no match (EC-01b) | ✅ |
| UC-02 | ViewForecast — WeatherForecast loaded via the Open-Meteo forecast provider, served from a ~10-minute server-side cache per Location (EC-02c/EC-02d); 5 day cards; "keine Angabe" when the UV index is missing (EC-02b); German error on provider failure (EC-02a → WeatherProviderUnavailableException) | ✅ |
| UC-03 | ChangeLocation — latest selection wins, stale responses discarded (EC-03a); on load failure the error is shown and previously displayed data stays (EC-03b) | ✅ |
| UC-04 | ShowSunscreenRecommendation — UvIndex mapped to WHO UvRiskLevel (boundary values belong to the higher level, EC-04a) with German recommendation; negative UvIndex rejected (EC-04c) | ✅ |

All edge cases EC-01a–EC-04c from the requirements are implemented; derived test names follow the
UC/EC IDs listed in [requirements.md](./requirements.md).

## Data Providers

- **Open-Meteo Geocoding API** and **Open-Meteo Forecast API** — free, no API key; outbound via
  typed `HttpClient` (`IHttpClientFactory`) with timeout. Only the search text and coordinates
  leave the system (GDPR: no personal data stored). See [decisions.md](./decisions.md).

## Test Results

Full suite, Phase 5 (`dotnet test --solution BlazorMAS.slnx --no-progress`, Microsoft.Testing.Platform — see [runbook.md](./runbook.md)):

| Test project | Total | Passed | Failed | Skipped |
|---|---:|---:|---:|---:|
| BlazorMAS.Domain.Tests | 48 | 48 | 0 | 0 |
| BlazorMAS.Application.Tests | 4 | 4 | 0 | 0 |
| BlazorMAS.Infrastructure.Tests | 9 | 9 | 0 | 0 |
| BlazorMAS.Tests (bUnit) | 3 | 3 | 0 | 0 |
| **Total** | **64** | **64** | **0** | **0** |

## Review Gates

| Batch | Slices | Gate |
|---|---|---|
| R1 | S00, S01, S02 | fix → 2 high (R1-01 complexity, R1-02 missing timeout test) fixed, delta clean |
| R2 | S03, S04, S05 | auto (0 critical/high, 3 medium, 2 low) |
| R3 | S06, S07 | fix: R3-01 → ok (partly fixed, strict cyclomatic count still 6–8) |
| R4 | S08, S09 | ok (R4-01 complexity 6, not fixed) |
| Security (all slices) | — | ok (0 critical, 1 important S01-S not fixed, 6 suggestions) |
| Deferred issues | — | skip |

Details per batch in [decisions.md](./decisions.md).

## Open Points

Accepted/skipped findings, verbatim:

- S01-S 🟠 (accepted, open): no rate limiting/geocoding cache for outbound Open-Meteo requests (DependencyInjection.cs:24) — risk of provider throttling for all users.
- R4-01 🟠 (accepted, open): Weather.razor LoadWeatherForecastAsync cyclomatic complexity 6; extract HandleLoadFailure.
- R3-01 🟠 (partly fixed): OpenMeteoWeatherForecastProvider MapForecast/HasCompleteDailyData complexity 6-8 by strict count.
- R1-03 / S02-S 🟡: missing lat/lon becomes 0/0 and NaN not rejected in Location (OpenMeteoLocationProvider.cs:98, Location.cs:44).
- R1-04 🟡: requested URL/encoding not asserted in tests.
- R1-05 / R2-04 🟢: test projects use Microsoft.NET.Sdk + MSTest instead of MSTest.Sdk (needed for global.json runner).
- R1-06 🟢: older search result can overwrite list after newer keystroke (LocationSearch.razor:64).
- R1-07 🟢, R1-08 🟢: no tests for caller-cancellation passthrough and for skipping invalid geocoding entries.
- R2-01 🟡: DailyForecast constructor has 7 parameters.
- R2-02 🟡: literal thresholds in UvIndex/CloudCover.
- R2-03 🟡: no tests for WeatherForecast invariants and min>max check.
- R2-05 🟢: null element in daily list throws NullReferenceException.
- R3-02 🟡: magic strings in forecast provider and cache.
- R3-03 / S05-S 🟡: cache key ignores time zone/place name.
- R3-04 🟡: EC-02a tested only for HTTP 500; timeout, malformed JSON, errors-not-cached untested.
- R3-05 🟢: rename `i` to `dayIndex` in MapDailyForecast.
- R4-02 🟡: "Heute" header derived from CurrentConditions instead of an IsToday parameter.
- S03-S 🟡: place name logged at Information level in WeatherForecastService.
- S04-S 🟡: MemoryCache without SizeLimit.
- S06-S 🟡: no Content-Security-Policy header; SRI hash not verified against the released file.
- S07-S 🟡: geocoding results not capped at MAX_RESULTS; no MaxResponseContentBufferSize.

## Out of Scope (unchanged)

Hourly forecast, unit switching, favorites, browser geolocation, weather warnings/precipitation/maps,
localization, persisting the last selected Location, authentication, database.
