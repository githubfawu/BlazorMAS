---
type: architecture
plan_id: 20261107-weather-forecast
feature: Weather Forecast (Wetter-Seite)
status: complete
created: 2026-11-07
updated: 2026-11-07
tags: [feature, blazor]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Architecture — Weather Forecast

Clean Architecture layers introduced by this feature on the on-disk solution `BlazorMAS.slnx`
(the repository instructions name `MAS_BlazorWebApp.*`; the plan fixed the on-disk names).

## Dependency Rule

```mermaid
graph TD
    UI[BlazorMAS — UI: Weather page, LocationSearch, DailyForecastCard]
    APP[BlazorMAS.Application — LocationSearchService, WeatherForecastService, provider interfaces]
    DOM[BlazorMAS.Domain — Location, WeatherForecast, value objects, domain exception]
    INF[BlazorMAS.Infrastructure — Open-Meteo clients, CachingWeatherForecastProvider]
    UI --> APP
    UI --> INF
    INF --> APP
    INF --> DOM
    APP --> DOM
```

Inner layers reference no outer layer. `ILocationProvider` and `IWeatherForecastProvider` are declared
in Application and implemented in Infrastructure; the composition root (`BlazorMAS/Program.cs`) calls
`AddApplication()` and `AddInfrastructure()`. The UI imports Domain namespaces directly because the
Application layer introduces no DTOs — services return the domain **Location** / **WeatherForecast**
(plan S01 decision 3, S06 report). See [decisions.md](./decisions.md).

## Key Domain Entities

| Entity / VO / Enum | File | Note (from plan.md / requirements glossary) |
|---|---|---|
| Location | [Location.cs](../../../BlazorMAS.Domain/Locations/Location.cs) | Value Object — selectable place (name, region, country, latitude, longitude, time zone) |
| LocationQuery | [LocationQuery.cs](../../../BlazorMAS.Domain/Locations/LocationQuery.cs) | Value Object — user-entered search text (place name or postal code, any country) |
| WeatherProviderUnavailableException | [WeatherProviderUnavailableException.cs](../../../BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs) | Domain Exception — provider unreachable / timeout / error |
| UvIndex | [UvIndex.cs](../../../BlazorMAS.Domain/WeatherForecasts/UvIndex.cs) | Value Object — daily maximum UV index, may be unknown; negative rejected (EC-04c) |
| UvRiskLevel | [UvRiskLevel.cs](../../../BlazorMAS.Domain/WeatherForecasts/UvRiskLevel.cs) | Value Object (enum) — WHO category; boundary value belongs to the higher level (EC-04a) |
| SunscreenRecommendation | [SunscreenRecommendation.cs](../../../BlazorMAS.Domain/WeatherForecasts/SunscreenRecommendation.cs) | Value Object — German advice text incl. SPF hint, derived from UvRiskLevel |
| Temperature | [Temperature.cs](../../../BlazorMAS.Domain/WeatherForecasts/Temperature.cs) | Value Object — degrees Celsius |
| WindSpeed | [WindSpeed.cs](../../../BlazorMAS.Domain/WeatherForecasts/WindSpeed.cs) | Value Object — km/h, used for daily wind peak and gust peak |
| CloudCover | [CloudCover.cs](../../../BlazorMAS.Domain/WeatherForecasts/CloudCover.cs) | Value Object — percent 0–100 mapped to a CloudCoverLevel |
| CloudCoverLevel | [CloudCoverLevel.cs](../../../BlazorMAS.Domain/WeatherForecasts/CloudCoverLevel.cs) | Value Object (enum) — Clear/Fair/Cloudy/Overcast with icon and German label |
| WeatherForecast | [WeatherForecast.cs](../../../BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs) | Aggregate Root — current conditions plus 5 DailyForecasts (today + next 4) |
| DailyForecast | [DailyForecast.cs](../../../BlazorMAS.Domain/WeatherForecasts/DailyForecast.cs) | Entity — one calendar day: min/max temperature, cloud cover, wind peak, gust peak, UV index |
| CurrentConditions | [CurrentConditions.cs](../../../BlazorMAS.Domain/WeatherForecasts/CurrentConditions.cs) | Value Object — current temperature in °C of the selected Location |

## Layer Components

| Layer | Component | File | Responsibility |
|---|---|---|---|
| Application | ILocationSearchService / LocationSearchService | [LocationSearchService.cs](../../../BlazorMAS.Application/Locations/LocationSearchService.cs) | UC-01 — min-length rule (EC-01a), delegates to ILocationProvider |
| Application | ILocationProvider | [ILocationProvider.cs](../../../BlazorMAS.Application/Locations/ILocationProvider.cs) | Geocoding port implemented in Infrastructure |
| Application | IWeatherForecastService / WeatherForecastService | [WeatherForecastService.cs](../../../BlazorMAS.Application/WeatherForecasts/WeatherForecastService.cs) | UC-02/UC-03 — ViewForecastAsync via IWeatherForecastProvider |
| Application | IWeatherForecastProvider | [IWeatherForecastProvider.cs](../../../BlazorMAS.Application/WeatherForecasts/IWeatherForecastProvider.cs) | Forecast port implemented in Infrastructure |
| Application | AddApplication() | [DependencyInjection.cs](../../../BlazorMAS.Application/DependencyInjection.cs) | Service registration |
| Infrastructure | OpenMeteoLocationProvider | [OpenMeteoLocationProvider.cs](../../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs) | Typed Open-Meteo Geocoding client (UC-01, EC-01c/EC-01d) |
| Infrastructure | OpenMeteoWeatherForecastProvider | [OpenMeteoWeatherForecastProvider.cs](../../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs) | Typed Open-Meteo Forecast client; invalid responses → WeatherProviderUnavailableException |
| Infrastructure | CachingWeatherForecastProvider | [CachingWeatherForecastProvider.cs](../../../BlazorMAS.Infrastructure/WeatherForecasts/CachingWeatherForecastProvider.cs) | Decorator, IMemoryCache + TimeProvider, ~10 min per Location (EC-02c/EC-02d) |
| Infrastructure | AddInfrastructure() | [DependencyInjection.cs](../../../BlazorMAS.Infrastructure/DependencyInjection.cs) | HttpClient/typed clients, cache registration |
| UI | Weather page | [Weather.razor](../../../BlazorMAS/Components/Pages/Weather.razor) | UC-02/UC-03 — loads forecast, latest-selection-wins, keeps previous data on error |
| UI | LocationSearch | [LocationSearch.razor](../../../BlazorMAS/Components/Weather/LocationSearch.razor) | UC-01 — search-as-you-type with debounce, result list |
| UI | DailyForecastCard | [DailyForecastCard.razor](../../../BlazorMAS/Components/Weather/DailyForecastCard.razor) | Renders one DailyForecast incl. UV index and SunscreenRecommendation |
| UI | Composition root | [Program.cs](../../../BlazorMAS/Program.cs) | AddApplication/AddInfrastructure, typed HttpClients |

## Request Flows

```mermaid
sequenceDiagram
    participant U as Anonymous User
    participant C as Weather page / LocationSearch
    participant S as Application service
    participant P as CachingWeatherForecastProvider
    participant O as Open-Meteo API
    U->>C: type place name / postal code
    C->>S: SearchLocationAsync(LocationQuery)
    S->>O: geocoding request (via ILocationProvider)
    O-->>S: Locations (name, region, country)
    U->>C: select a Location
    C->>S: ViewForecastAsync(Location)
    S->>P: GetForecastAsync(Location)
    alt cache hit (EC-02c)
        P-->>S: cached WeatherForecast
    else miss / expired (EC-02d)
        P->>O: forecast request (via IWeatherForecastProvider)
        O-->>P: payload → WeatherForecast
    end
    S-->>C: WeatherForecast
    C-->>U: 5 day cards (today + 4), German labels
```

Provider failure at either port raises `WeatherProviderUnavailableException`, which the page turns into
an understandable German error (EC-01c, EC-02a); on a failed Location change the previously displayed
data stays (EC-03b). No database, no migrations — the selected Location is never persisted.
