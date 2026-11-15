---
type: architecture
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: complete
created: 2026-11-15
updated: 2026-11-15
tags: [feature, blazor, weather-forecast, location]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Architecture — Weather Forecast

Clean Architecture layers in `BlazorMAS.slnx` (layer projects created in S00-setup). Components call Application
services via DI — no direct HTTP calls from the component. No database, no persistence, no migrations.
External data comes from the Open-Meteo Geocoding and Forecast APIs via typed `HttpClient`
(`IHttpClientFactory`); `WeatherForecast`s are cached server-side in `IMemoryCache` (~10 min per `Location`).

## Key Domain Entities
One row per file under `BlazorMAS.Domain/**` (slice = where the file was created, per [plan.md](./plan.md)).

| Entity / Value Object / Enum | File | Notes |
|------------------------------|------|-------|
| `Location` | [Locations/Location.cs](../../../BlazorMAS.Domain/Locations/Location.cs) | VO (S01) — selectable place: name, region, country, latitude, longitude, time zone |
| `LocationQuery` | [Locations/LocationQuery.cs](../../../BlazorMAS.Domain/Locations/LocationQuery.cs) | VO (S01) — user-entered search text (place name or postal code, any country) |
| `WeatherProviderUnavailableException` | [Exceptions/WeatherProviderUnavailableException.cs](../../../BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs) | Domain exception (S02) — provider unreachable, times out, or returns an error |
| `UvIndex` | [WeatherForecasts/UvIndex.cs](../../../BlazorMAS.Domain/WeatherForecasts/UvIndex.cs) | VO (S03) — daily maximum UV index (non-negative); may be unknown |
| `UvRiskLevel` | [WeatherForecasts/UvRiskLevel.cs](../../../BlazorMAS.Domain/WeatherForecasts/UvRiskLevel.cs) | Enum VO (S03) — WHO category: Low (0–2), Moderate (3–5), High (6–7), VeryHigh (8–10), Extreme (11+) |
| `SunscreenRecommendation` | [WeatherForecasts/SunscreenRecommendation.cs](../../../BlazorMAS.Domain/WeatherForecasts/SunscreenRecommendation.cs) | VO (S03) — German advice text incl. SPF hint derived from a `UvRiskLevel` |
| `Temperature` | [WeatherForecasts/Temperature.cs](../../../BlazorMAS.Domain/WeatherForecasts/Temperature.cs) | VO (S04) — temperature in degrees Celsius |
| `WindSpeed` | [WeatherForecasts/WindSpeed.cs](../../../BlazorMAS.Domain/WeatherForecasts/WindSpeed.cs) | VO (S04) — wind speed in km/h; daily wind peak and gust peak |
| `CloudCover` | [WeatherForecasts/CloudCover.cs](../../../BlazorMAS.Domain/WeatherForecasts/CloudCover.cs) | VO (S04) — percent (0–100) mapped to a `CloudCoverLevel` |
| `CloudCoverLevel` | [WeatherForecasts/CloudCoverLevel.cs](../../../BlazorMAS.Domain/WeatherForecasts/CloudCoverLevel.cs) | Enum VO (S04) — Clear (0–20 %), Fair (21–50 %), Cloudy (51–80 %), Overcast (81–100 %); icon + German label |
| `CurrentConditions` | [WeatherForecasts/CurrentConditions.cs](../../../BlazorMAS.Domain/WeatherForecasts/CurrentConditions.cs) | VO (S05) — current temperature in °C of the selected `Location` |
| `DailyForecast` | [WeatherForecasts/DailyForecast.cs](../../../BlazorMAS.Domain/WeatherForecasts/DailyForecast.cs) | Entity (S05) — one calendar day: min/max `Temperature`, `CloudCover`, wind peak, gust peak, `UvIndex` |
| `WeatherForecast` | [WeatherForecasts/WeatherForecast.cs](../../../BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs) | Aggregate root (S05) — `CurrentConditions` plus 5 `DailyForecast`s (today + next 4 days) |

## Components and Dependency Rules
```mermaid
flowchart LR
    subgraph UI["BlazorMAS — UI (Blazor Interactive Server)"]
        WeatherPage["Weather.razor (page)"]
        LocationSearch["LocationSearch.razor (debounced search)"]
        DailyForecastCard["DailyForecastCard.razor (day card)"]
    end
    subgraph App["BlazorMAS.Application"]
        LocationSearchService["LocationSearchService"]
        WeatherForecastService["WeatherForecastService"]
        ILocationProvider["ILocationProvider"]
        IWeatherForecastProvider["IWeatherForecastProvider"]
    end
    subgraph Infra["BlazorMAS.Infrastructure"]
        OpenMeteoLocationProvider["OpenMeteoLocationProvider (typed HttpClient)"]
        OpenMeteoWeatherForecastProvider["OpenMeteoWeatherForecastProvider (typed HttpClient)"]
        CachingWeatherForecastProvider["CachingWeatherForecastProvider (decorator, IMemoryCache)"]
    end
    Domain["BlazorMAS.Domain — entities, value objects, enums, exceptions"]

    WeatherPage -->|DI| LocationSearchService
    WeatherPage -->|DI| WeatherForecastService
    LocationSearch -->|DI| LocationSearchService
    LocationSearchService --> ILocationProvider
    WeatherForecastService --> IWeatherForecastProvider
    OpenMeteoLocationProvider -.implements.-> ILocationProvider
    OpenMeteoWeatherForecastProvider -.implements.-> IWeatherForecastProvider
    CachingWeatherForecastProvider -.decorates.-> IWeatherForecastProvider
    App --> Domain
    Infra --> App
    UI --> App
    UI -.DI only (AddInfrastructure in Program.cs).-> Infra
```

Dependency rules: `UI → Application → Domain`; `Infrastructure → Application` (implements the provider
interfaces); the UI references `Infrastructure` for DI registration only. Inner layers never reference
outer layers.

## Forecast Flow (UC-01 → UC-02 → UC-03)
```mermaid
sequenceDiagram
    participant U as Anonymous User
    participant P as Weather.razor
    participant LS as LocationSearchService
    participant GP as OpenMeteoLocationProvider
    participant WS as WeatherForecastService
    participant CP as CachingWeatherForecastProvider
    participant FP as OpenMeteoWeatherForecastProvider

    U->>P: types place name / postal code (debounce, ≥ 2 chars)
    P->>LS: SearchLocationAsync(LocationQuery)
    LS->>GP: geocoding query (Open-Meteo)
    GP-->>LS: matching Locations (name, region, country)
    LS-->>P: result list
    U->>P: selects a Location
    P->>WS: ViewForecastAsync(Location)
    WS->>CP: load WeatherForecast
    alt cache hit (~10 min per Location)
        CP-->>WS: cached WeatherForecast
    else cache miss
        CP->>FP: forecast query (current + daily, Location time zone)
        FP-->>CP: WeatherForecast (5 DailyForecast)
    end
    WS-->>P: WeatherForecast
    P-->>U: today + next 4 days (DailyForecastCard per day)
    Note over P: UC-03: re-selecting a Location repeats the load; latest selection wins, stale responses discarded
```
