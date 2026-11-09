---
type: feature-readme
plan_id: 20261107-weather-forecast
pbi: ""
feature: Weather Forecast
status: complete
created: 2026-11-10
updated: 2026-11-10
tags: [feature, blazor, weather]
related: [architecture.md, decisions.md, requirements.md, plan.md]
---

# Weather Forecast Feature Documentation

## Overview

This feature implements a weather forecast application using the Blazor Web App framework. The application allows users to search for locations by name or postal code and view weather forecasts for the selected location. The weather data is fetched from the Open-Meteo API.

## Key Features

- **Location Search**: Users can search for locations by name or postal code, with results displayed in a list for selection.
- **Weather Forecast**: Displays current weather conditions and a 5-day forecast for the selected location.
- **Sunscreen Recommendation**: Provides UV index-based sunscreen recommendations based on WHO guidelines.
- **Responsive UI**: The application is designed to be responsive and user-friendly, with a clean and modern interface.

## Architecture

The application follows a Clean Architecture approach, with the following layers:

1. **Domain Layer**: Contains the core business logic, entities, and value objects.
2. **Application Layer**: Contains the application services and interfaces that interact with the domain layer.
3. **Infrastructure Layer**: Contains the implementation details for external services, such as the Open-Meteo API.
4. **UI Layer**: Contains the Blazor components and pages that make up the user interface.

## Key Domain Entities

| Entity | File | Note |
|-------|------|------|
| Location | `BlazorMAS.Domain/Locations/Location.cs` | Represents a location with name, region, country, latitude, longitude, and time zone. |
| LocationQuery | `BlazorMAS.Domain/Locations/LocationQuery.cs` | Represents a user-entered search query. |
| WeatherForecast | `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs` | Represents a weather forecast for a location. |
| CurrentConditions | `BlazorMAS.Domain/WeatherForecasts/CurrentConditions.cs` | Represents the current weather conditions for a location. |
| DailyForecast | `BlazorMAS.Domain/WeatherForecasts/DailyForecast.cs` | Represents a daily weather forecast. |
| Temperature | `BlazorMAS.Domain/WeatherForecasts/Temperature.cs` | Represents a temperature in degrees Celsius. |
| CloudCover | `BlazorMAS.Domain/WeatherForecasts/CloudCover.cs` | Represents cloud cover in percent. |
| CloudCoverLevel | `BlazorMAS.Domain/WeatherForecasts/CloudCoverLevel.cs` | Represents the level of cloud cover. |
| WindSpeed | `BlazorMAS.Domain/WeatherForecasts/WindSpeed.cs` | Represents wind speed in kilometers per hour. |
| UvIndex | `BlazorMAS.Domain/WeatherForecasts/UvIndex.cs` | Represents the UV index. |
| UvRiskLevel | `BlazorMAS.Domain/WeatherForecasts/UvRiskLevel.cs` | Represents the risk level of the UV index. |
| SunscreenRecommendation | `BlazorMAS.Domain/WeatherForecasts/SunscreenRecommendation.cs` | Represents a sunscreen recommendation based on the UV index. |
| WeatherProviderUnavailableException | `BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` | Represents an exception when the weather provider is unavailable. |

## Use Cases

### UC-01: SearchLocation
- **Actor**: Anonymous User
- **Precondition**: Weather page is open
- **Steps**:
  1. User types a place name or postal code into the search field
  2. After a debounce and at least 2 characters, the system queries the geocoding provider
  3. System shows a result list with name, region, and country per Location
- **Success**: Matching Locations are listed and one can be selected

### UC-02: ViewForecast
- **Actor**: Anonymous User
- **Precondition**: User has selected a Location (UC-01)
- **Steps**:
  1. System loads the WeatherForecast for the Location
  2. System shows for today: current temperature in °C plus min/max, cloud cover icon with label, wind peak and gust peak in km/h, UV index with sunscreen recommendation
  3. System shows the next 4 days in the same form, except that no current temperature is shown (min/max only)
- **Success**: 5 day cards (today + 4) are visible with all values; days are calendar days in the Location's time zone

### UC-03: ChangeLocation
- **Actor**: Anonymous User
- **Precondition**: A WeatherForecast is displayed
- **Steps**:
  1. User searches and selects a different Location
  2. System loads the WeatherForecast for the new Location and replaces the displayed data
- **Success**: Page shows only data of the newly selected Location

### UC-04: ShowSunscreenRecommendation
- **Actor**: Anonymous User
- **Precondition**: A DailyForecast with a UvIndex is displayed
- **Steps**:
  1. System maps the daily UvIndex to a UvRiskLevel (WHO scale)
  2. System shows the UV index and the SunscreenRecommendation for that day
- **Success**: Each day shows UV index and a matching German recommendation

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
| EC-04a | UC-04 | UV index exactly at 2/3, 5/6, 7/8, 10/11 | Upper-class boundary belongs to the higher level |
| EC-04b | UC-04 | UV index unknown | No recommendation |
| EC-04c | UC-04 | UV index negative | Throw ArgumentOutOfRangeException |

## Test Results

Total: 21 tests
Passed: 21
Failed: 0
Skipped: 0

## Gate Log

- R1 (S00, S01, S02): review 2 critical/6 high | gate: "fix: R1-01 and R1-02" (R1-02 → ADR 0001), then "ok"
- R2 (S03, S04, S05): 0 critical/3 high | gate: "ok"
- R3 (S06, S07): 1 critical/4 high | gate: "fix R3-01" then "ok"
- R4 (S08, S09): 0 critical/4 high | gate: "ok"
- Security (all slices): 0 critical/2 important | gate: "ok"
- Deferred issues | gate: "skip"

## Open Points

### Accepted Open (High/Important)

- R4-01: "Heute" header never shown (DailyForecastCard DayNumber==0)
- R4-02: values not formatted de-DE/0 decimals
- R4-03: handler name HandleLocationSelected vs LoadWeatherForecastAsync
- R4-04: no UI tests for card output/EC-02a/EC-02b
- SEC-01: no global rate limit for outbound Open-Meteo calls (CWE-770)
- SEC-02: provider response validation gaps incl. missing temperature_2m→0 °C and complexity
- R1-03: result list not cleared on selection
- R1-04: catch(Exception) in LocationSearch
- R1-06: OpenMeteoLocationProvider complexity
- R1-07: test name prefix OpenMeteo_
- R1-08: weak UC-01 tests
- R2-01/R2-02: UvIndex.RiskLevel/CloudCover.Level complexity
- R2-03: UC-04 test covers 1 of 5 texts

### Skipped Medium/Low

- R1-09..R1-17
- R2-04..R2-16
- R3-06..R3-13
- R4-05..R4-17 (R4-10: explicit AngleSharp pin in BlazorMAS.Tests.csproj added to silence GHSA-pgww-w46g-26qg from transitive bunit dependency — needs NuGet-policy decision)
- SEC-03-S..SEC-11-S (SEC-09-S security headers, SEC-10-S AllowedHosts, SEC-11-S package audit)

## Related Documentation

- [Architecture](./architecture.md)
- [Decisions](./decisions.md)
- [Obstacles](./obstacles.md)
- [Requirements](./requirements.md)
- [Plan](./plan.md)
