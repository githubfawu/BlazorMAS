---
type: requirements
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: complete
created: 2026-11-07
updated: 2026-11-15
tags: [feature, blazor, weather-forecast, location]
related: [README.md, architecture.md, decisions.md, plan.md]
archived: true
archived_date: 2026-11-15
---

# Requirements — Weather Forecast (Wetter-Seite)
plan_id: 20261107-weather-forecast
date: 2026-11-07

Context: Solution `BlazorMAS.slnx`, single UI project `BlazorMAS` (Blazor Web App, Interactive Server, .NET 10). The page `BlazorMAS/Components/Pages/Weather.razor` currently shows random template data and is replaced by a real forecast. Repository instructions refer to `MAS_BlazorWebApp.*`; the on-disk project name is `BlazorMAS` — the plan must decide the layer project names (e.g. `BlazorMAS.Domain`, `BlazorMAS.Application`, `BlazorMAS.Infrastructure`, `BlazorMAS.*.Tests`).

Language: code, identifiers and docs in English; UI texts in German.

## DDD Glossary (Ubiquitous Language)
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Location | Selectable place (name, region, country, latitude, longitude, time zone) found by place name or postal code | Value Object |
| LocationQuery | User-entered search text (place name or postal code, any country) | Value Object |
| WeatherForecast | Weather data of one Location: current conditions plus 5 daily forecasts (today + next 4 days) | Aggregate Root |
| CurrentConditions | Current temperature in °C of the selected Location | Value Object |
| DailyForecast | Forecast for one calendar day: min/max temperature, cloud cover, wind peak, gust peak, UV index | Entity |
| Temperature | Temperature in degrees Celsius | Value Object |
| CloudCover | Cloud cover in percent (0–100) mapped to a CloudCoverLevel | Value Object |
| CloudCoverLevel | Clear (0–20 %), Fair (21–50 %), Cloudy (51–80 %), Overcast (81–100 %); each has an icon and a German label | Value Object (enum) |
| WindSpeed | Wind speed in km/h; used for daily wind peak and gust peak | Value Object |
| UvIndex | Daily maximum UV index (non-negative number); may be unknown | Value Object |
| UvRiskLevel | WHO category of a UvIndex: Low (0–2), Moderate (3–5), High (6–7), VeryHigh (8–10), Extreme (11+) | Value Object (enum) |
| SunscreenRecommendation | German advice text (incl. sun protection factor hint) derived from a UvRiskLevel | Value Object |
| WeatherProviderUnavailableException | Raised when the external provider cannot be reached, times out or returns an error | Domain Exception |

Naming note: all terms above (and only those) may appear in code. "Wind peak" = daily maximum wind speed; "gust peak" = daily maximum gust speed.

## Use Cases

### UC-01: SearchLocation
- **Actor:** Anonymous User
- **Precondition:** Weather page is open
- **Steps:**
  1. User types a place name or postal code (any country) into the search field
  2. After a debounce and at least 2 characters, the system queries the geocoding provider
  3. System shows a result list with name, region and country per Location
- **Success:** Matching Locations are listed and one can be selected
- **Test derivation:**
  - HAPPY PATH → `LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations`
  - HAPPY PATH (postal code) → `LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations`
  - EC-01a: query shorter than 2 characters → `LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall`
  - EC-01b: no results → `LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult`
  - EC-01c: provider unavailable → `LocationSearch_EC01c_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException`
  - EC-01d: ambiguous names → `LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry`

### UC-02: ViewForecast
- **Actor:** Anonymous User
- **Precondition:** User has selected a Location (UC-01)
- **Steps:**
  1. System loads the WeatherForecast for the Location (server-side cache, about 10 minutes per Location)
  2. System shows for today: current temperature in °C plus min/max, cloud cover icon with label, wind peak and gust peak in km/h, UV index with sunscreen recommendation
  3. System shows the next 4 days in the same form, except that no current temperature is shown (min/max only)
- **Success:** 5 day cards (today + 4) are visible with all values; days are calendar days in the Location's time zone
- **Test derivation:**
  - HAPPY PATH → `WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts`
  - HAPPY PATH (today) → `WeatherForecast_UC02_Today_IncludesCurrentTemperatureInCelsius`
  - HAPPY PATH (cloud) → `CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel`
  - HAPPY PATH (wind) → `DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh`
  - EC-02a: provider unavailable → `WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException`
  - EC-02b: missing UV value → `DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation`
  - EC-02c: repeated request within cache window → `WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain`
  - EC-02d: cache expired → `WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain`

### UC-03: ChangeLocation
- **Actor:** Anonymous User
- **Precondition:** A WeatherForecast is displayed
- **Steps:**
  1. User searches and selects a different Location
  2. System loads the WeatherForecast for the new Location and replaces the displayed data
- **Success:** Page shows only data of the newly selected Location
- **Test derivation:**
  - HAPPY PATH → `WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation`
  - EC-03a: rapid change, old response arrives late → `WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse`
  - EC-03b: loading of new location fails → `WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData`

### UC-04: ShowSunscreenRecommendation
- **Actor:** Anonymous User
- **Precondition:** A DailyForecast with a UvIndex is displayed
- **Steps:**
  1. System maps the daily UvIndex to a UvRiskLevel (WHO scale)
  2. System shows the UV index and the SunscreenRecommendation for that day
- **Success:** Each day shows UV index and a matching German recommendation:
  - Low (0–2): no sunscreen needed
  - Moderate (3–5): sunscreen SPF 15–30 recommended
  - High (6–7): SPF 30–50, seek shade around midday
  - VeryHigh (8–10): SPF 50+, avoid midday sun, cover up
  - Extreme (11+): SPF 50+, avoid staying outdoors, full protection
- **Test derivation:**
  - HAPPY PATH → `SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel`
  - EC-04a: boundary values 2/3, 5/6, 7/8, 10/11 → `UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel`
  - EC-04b: UV index missing → `SunscreenRecommendation_EC04b_WhenUvIndexUnknown_ReturnsNoRecommendation`
  - EC-04c: negative or invalid UV index → `UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException`

## Edge Cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-01a | UC-01 | Query shorter than 2 characters | No provider call, no result list |
| EC-01b | UC-01 | Provider returns no match | German hint "Kein Ort gefunden" |
| EC-01c | UC-01 | Provider unreachable / timeout / error | Throw WeatherProviderUnavailableException; UI shows understandable German error |
| EC-01d | UC-01 | Same place name exists several times | Result list shows region and country to disambiguate |
| EC-02a | UC-02 | Provider unreachable / timeout / error | Throw WeatherProviderUnavailableException; UI shows understandable German error |
| EC-02b | UC-02 | UV index missing in provider response | Day shows "keine Angabe" and no sunscreen recommendation |
| EC-02c | UC-02 | Same Location requested again within cache window | Served from cache, no provider call |
| EC-02d | UC-02 | Cache entry older than the cache window | Data reloaded from provider |
| EC-03a | UC-03 | Location changed again before previous load finished | Stale response discarded, latest selection wins |
| EC-03b | UC-03 | Loading new Location fails | Error shown, previously displayed data stays |
| EC-04a | UC-04 | UV index exactly at 2/3, 5/6, 7/8, 10/11 | Upper-class boundary belongs to the higher level (3 = Moderate, 6 = High, 8 = VeryHigh, 11 = Extreme) |
| EC-04b | UC-04 | UV index unknown | No recommendation |
| EC-04c | UC-04 | UV index negative | Throw ArgumentOutOfRangeException |

## Security-Sensitive Use Cases
| Use Case | Reason | Review Required |
|----------|--------|-----------------|
| UC-01: SearchLocation | User-supplied free text is sent to an external API (URL encoding / injection, length limit, rate limiting, privacy: search term leaves the system) | ✅ After slice implementation |
| UC-02: ViewForecast | Outbound HTTP to external provider (timeouts, HTTPS only, no secrets, response validation, cache key built from validated coordinates) | ✅ After slice implementation |

UC-03 and UC-04 involve no user-supplied data beyond UC-01/UC-02.

## Technical Constraints
- Hosting: not decided; local run (`dotnet run --project BlazorMAS`) is sufficient
- Authentication: none (anonymous page)
- Database: none; no persistence, the selected Location is NOT stored (page starts without a Location)
- External provider: Open-Meteo Geocoding API (name and postal code search, all countries) and Open-Meteo Forecast API (current temperature, daily min/max temperature, cloud cover, max wind speed, max gusts in km/h, max UV index; time zone derived from Location); free, no API key; accessed via `HttpClient`/`IHttpClientFactory` with timeout
- UI: Blazor Interactive Server; search-as-you-type with debounce, minimum 2 characters, selection from result list; UI language German
- Units: temperature °C, wind and gusts km/h
- Icons: Bootstrap Icons (already in `wwwroot/lib/bootstrap-icons`), no new NuGet or npm packages
- Caching: short server-side cache (about 10 minutes per Location) via `IMemoryCache`
- Architecture: Clean Architecture layers per repository instructions; components call Application services via DI, no direct HTTP calls from the component
- Testing: MSTest; provider accessed behind an Application interface and replaced by hand-written fakes in tests; derived test names as listed above
- Compliance: GDPR — only the search text and coordinates are sent to Open-Meteo; no personal data stored
- Performance: no hard targets; searching and loading must not block the UI (async, cancellation of superseded requests)

## Out of Scope
- Hourly forecast
- Fahrenheit or unit switching
- Favorites / several locations at once
- Location detection via browser geolocation
- Weather warnings, precipitation details, maps
- Multi-language UI (localization)
- Persisting the last selected location
- Authentication, user accounts, database
