---
type: architecture
plan_id: 20261107-weather-forecast
pbi: ""
feature: Weather Forecast (Wetter-Seite)
status: complete
created: 2026-11-09
updated: 2026-11-09
tags: [feature, blazor]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Architecture — Weather Forecast (Wetter-Seite)

## Key Domain Entities

One row per distinct file under `BlazorMAS.Domain/**` (sourced from `plan.md`; notes trimmed from
the plan / DDD glossary).

| Entity / Value Object / Enum | File | Note |
|------------------------------|------|------|
| Location | `../../../BlazorMAS.Domain/Locations/Location.cs` | Selectable place (name, region, country, latitude, longitude, time zone) — Value Object |
| LocationQuery | `../../../BlazorMAS.Domain/Locations/LocationQuery.cs` | User-entered search text (place name or postal code, any country) — Value Object |
| WeatherProviderUnavailableException | `../../../BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` | Raised when the external provider cannot be reached, times out or returns an error |
| UvIndex | `../../../BlazorMAS.Domain/WeatherForecasts/UvIndex.cs` | Daily maximum UV index (non-negative); may be unknown — Value Object |
| UvRiskLevel | `../../../BlazorMAS.Domain/WeatherForecasts/UvRiskLevel.cs` | WHO category of a UvIndex: Low, Moderate, High, VeryHigh, Extreme — enum |
| SunscreenRecommendation | `../../../BlazorMAS.Domain/WeatherForecasts/SunscreenRecommendation.cs` | German advice text (incl. SPF hint) derived from a UvRiskLevel — Value Object |
| Temperature | `../../../BlazorMAS.Domain/WeatherForecasts/Temperature.cs` | Temperature in degrees Celsius — Value Object |
| WindSpeed | `../../../BlazorMAS.Domain/WeatherForecasts/WindSpeed.cs` | Wind speed in km/h; used for daily wind peak and gust peak — Value Object |
| CloudCover | `../../../BlazorMAS.Domain/WeatherForecasts/CloudCover.cs` | Cloud cover in percent (0–100) mapped to a CloudCoverLevel — Value Object |
| CloudCoverLevel | `../../../BlazorMAS.Domain/WeatherForecasts/CloudCoverLevel.cs` | Clear, Fair, Cloudy, Overcast; each has an icon and a German label — enum |
| WeatherForecast | `../../../BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs` | Weather data of one Location: current conditions plus 5 daily forecasts — Aggregate Root |
| DailyForecast | `../../../BlazorMAS.Domain/WeatherForecasts/DailyForecast.cs` | Forecast for one calendar day: min/max temperature, cloud cover, wind peak, gust peak, UV index — Entity |
| CurrentConditions | `../../../BlazorMAS.Domain/WeatherForecasts/CurrentConditions.cs` | Current temperature in °C of the selected Location — Value Object |

## Components

```mermaid
graph TD
    subgraph UI
        WP[Weather page]
        LS[LocationSearch]
        DFC[DailyForecastCard]
    end
    subgraph Application
        LSS[LocationSearchService]
        WFS[WeatherForecastService]
    end
    subgraph Infrastructure
        OMLP[OpenMeteoLocationProvider]
        OMWP[OpenMeteoWeatherForecastProvider]
        CWFP[CachingWeatherForecastProvider]
    end
    DOM[Domain]
    WP --> LS
    WP --> DFC
    WP --> LSS
    WP --> WFS
    LSS --> OMLP
    WFS --> CWFP
    CWFP --> OMWP
    LSS --> DOM
    WFS --> DOM
    OMLP --> DOM
    OMWP --> DOM
```

## Dependency Rules

- `UI → Application → Domain`
- `Infrastructure` implements Application interfaces (`ILocationProvider`, `IWeatherForecastProvider`);
  never referenced by Domain or Application.
- Components call Application services via DI — no direct HTTP calls from the component.
- `CachingWeatherForecastProvider` decorates `OpenMeteoWeatherForecastProvider` (`IMemoryCache`,
  `TimeProvider`, ~10 min per `Location`).

## Flows

```mermaid
sequenceDiagram
    participant U as User
    participant P as Weather page
    participant S as LocationSearchService
    participant G as OpenMeteoLocationProvider
    U->>P: types LocationQuery (debounce, min 2 chars)
    P->>S: SearchLocationAsync
    S->>G: geocoding lookup
    G-->>S: matching Locations
    S-->>P: result list (name, region, country)
```

```mermaid
sequenceDiagram
    participant U as User
    participant P as Weather page
    participant S as WeatherForecastService
    participant C as CachingWeatherForecastProvider
    participant F as OpenMeteoWeatherForecastProvider
    U->>P: selects Location
    P->>S: ViewForecastAsync
    S->>C: GetForecastAsync
    alt cache hit (within window)
        C-->>S: cached WeatherForecast
    else cache miss / expired
        C->>F: forecast lookup
        F-->>C: WeatherForecast
        C-->>S: WeatherForecast
    end
    S-->>P: 5 DailyForecast entries
    P-->>U: day cards (today + 4)
```
