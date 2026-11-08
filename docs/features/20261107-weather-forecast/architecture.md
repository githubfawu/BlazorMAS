---
type: architecture
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: complete
created: 2026-11-08
updated: 2026-11-08
tags: [feature, blazor, weather]
related: [README.md, decisions.md, plan.md, requirements.md]
---

# Architecture — Weather Forecast

Solution `BlazorMAS.slnx`; layer projects `BlazorMAS.Domain`, `BlazorMAS.Application`, `BlazorMAS.Infrastructure`, UI `BlazorMAS`. No persistence. See [README](./README.md) and [Plan](./plan.md).

## Key Domain Entities

Paths relative to this file. Notes taken from [plan.md](./plan.md).

| Entity | File | Note |
|--------|------|------|
| Location (VO) | [Location.cs](../../../BlazorMAS.Domain/Locations/Location.cs) | Selectable place from DDD Glossary (S01) |
| LocationQuery (VO) | [LocationQuery.cs](../../../BlazorMAS.Domain/Locations/LocationQuery.cs) | User-entered search text (S01) |
| WeatherProviderUnavailableException | [WeatherProviderUnavailableException.cs](../../../BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs) | Provider unreachable, timeout or error (S02) |
| UvIndex (VO) | [UvIndex.cs](../../../BlazorMAS.Domain/WeatherForecasts/UvIndex.cs) | Daily maximum UV index (S03) |
| UvRiskLevel (enum) | [UvRiskLevel.cs](../../../BlazorMAS.Domain/WeatherForecasts/UvRiskLevel.cs) | WHO category of a UvIndex (S03) |
| SunscreenRecommendation (VO) | [SunscreenRecommendation.cs](../../../BlazorMAS.Domain/WeatherForecasts/SunscreenRecommendation.cs) | German advice per UvRiskLevel (S03) |
| Temperature (VO) | [Temperature.cs](../../../BlazorMAS.Domain/WeatherForecasts/Temperature.cs) | Degrees Celsius (S04) |
| WindSpeed (VO) | [WindSpeed.cs](../../../BlazorMAS.Domain/WeatherForecasts/WindSpeed.cs) | km/h; wind peak and gust peak (S04) |
| CloudCover (VO) | [CloudCover.cs](../../../BlazorMAS.Domain/WeatherForecasts/CloudCover.cs) | Percent 0–100 (S04) |
| CloudCoverLevel (enum) | [CloudCoverLevel.cs](../../../BlazorMAS.Domain/WeatherForecasts/CloudCoverLevel.cs) | Clear, Fair, Cloudy, Overcast (S04) |
| WeatherForecast (AR) | [WeatherForecast.cs](../../../BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs) | Aggregate root of one Location (S05) |
| DailyForecast (entity) | [DailyForecast.cs](../../../BlazorMAS.Domain/WeatherForecasts/DailyForecast.cs) | One calendar day (S05) |
| CurrentConditions (VO) | [CurrentConditions.cs](../../../BlazorMAS.Domain/WeatherForecasts/CurrentConditions.cs) | Current temperature in °C (S05) |

## Application, Infrastructure and UI

| Artefact | File | Layer |
|----------|------|-------|
| ILocationProvider | [ILocationProvider.cs](../../../BlazorMAS.Application/Locations/ILocationProvider.cs) | Application |
| ILocationSearchService, LocationSearchService | [ILocationSearchService.cs](../../../BlazorMAS.Application/Locations/ILocationSearchService.cs), [LocationSearchService.cs](../../../BlazorMAS.Application/Locations/LocationSearchService.cs) | Application |
| IWeatherForecastProvider | [IWeatherForecastProvider.cs](../../../BlazorMAS.Application/WeatherForecasts/IWeatherForecastProvider.cs) | Application |
| IWeatherForecastService, WeatherForecastService | [IWeatherForecastService.cs](../../../BlazorMAS.Application/WeatherForecasts/IWeatherForecastService.cs), [WeatherForecastService.cs](../../../BlazorMAS.Application/WeatherForecasts/WeatherForecastService.cs) | Application |
| OpenMeteoLocationProvider | [OpenMeteoLocationProvider.cs](../../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs) | Infrastructure |
| OpenMeteoWeatherForecastProvider | [OpenMeteoWeatherForecastProvider.cs](../../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs) | Infrastructure |
| CachingWeatherForecastProvider (decorator) | [CachingWeatherForecastProvider.cs](../../../BlazorMAS.Infrastructure/WeatherForecasts/CachingWeatherForecastProvider.cs) | Infrastructure |
| AddApplication / AddInfrastructure | [Application DI](../../../BlazorMAS.Application/DependencyInjection.cs), [Infrastructure DI](../../../BlazorMAS.Infrastructure/DependencyInjection.cs) | Composition |
| LocationSearch | [LocationSearch.razor](../../../BlazorMAS/Components/Weather/LocationSearch.razor) | UI |
| DailyForecastCard | [DailyForecastCard.razor](../../../BlazorMAS/Components/Weather/DailyForecastCard.razor) | UI |
| Weather page | [Weather.razor](../../../BlazorMAS/Components/Pages/Weather.razor) | UI |

## Dependency Rule

```mermaid
flowchart LR
    UI[BlazorMAS UI] --> App[BlazorMAS.Application]
    UI -. read-only, ADR 0001 .-> Dom[BlazorMAS.Domain]
    UI -. DI only .-> Inf[BlazorMAS.Infrastructure]
    App --> Dom
    Inf -->|implements Application interfaces| App
    Inf --> Dom
```

## Flow: SearchLocation (UC-01)

```mermaid
flowchart LR
    LS[LocationSearch] --> SS[ILocationSearchService]
    SS --> LP[ILocationProvider]
    LP -.implemented by.-> OLP[OpenMeteoLocationProvider]
    OLP --> GEO[(Open-Meteo Geocoding API)]
```

## Flow: ViewForecast and ChangeLocation (UC-02, UC-03)

```mermaid
flowchart LR
    W[Weather page] --> FS[IWeatherForecastService]
    FS --> FP[IWeatherForecastProvider]
    FP -.implemented by.-> C[CachingWeatherForecastProvider]
    C -->|cache miss, IMemoryCache| O[OpenMeteoWeatherForecastProvider]
    O --> API[(Open-Meteo Forecast API)]
    W --> D[DailyForecastCard x5]
```

Related ADR: [0001](../../adr/0001-ui-may-use-domain-value-objects-and-exceptions.md).
