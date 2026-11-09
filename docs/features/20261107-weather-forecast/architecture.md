---
type: architecture
plan_id: 20261107-weather-forecast
pbi: ""
feature: Weather Forecast
status: complete
created: 2026-11-10
updated: 2026-11-10
tags: [architecture, blazor, weather]
related: [README.md, decisions.md, requirements.md, plan.md]
---

# Architecture Documentation

## Overview

The Weather Forecast feature is implemented using a Clean Architecture approach, with the following layers:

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

## Mermaid Diagrams

### Component Diagram

```mermaid
componentDiagram
    direction TB
    component "BlazorMAS" [
        component "Components" [
            component "Pages" [
                component "Weather.razor" [
                    component "LocationSearch.razor" [
                        component "DailyForecastCard.razor" [
                        ]
                    ]
                ]
            ]
        ]
    ]
    component "BlazorMAS.Domain" [
        component "Locations" [
            component "Location.cs" [
            ]
        ]
        component "WeatherForecasts" [
            component "WeatherForecast.cs" [
            ]
        ]
    ]
    component "BlazorMAS.Application" [
        component "Locations" [
            component "ILocationSearchService.cs" [
            ]
        ]
        component "WeatherForecasts" [
            component "IWeatherForecastService.cs" [
            ]
        ]
    ]
    component "BlazorMAS.Infrastructure" [
        component "OpenMeteo" [
            component "OpenMeteoLocationProvider.cs" [
            ]
        ]
        component "WeatherForecasts" [
            component "CachingWeatherForecastProvider.cs" [
            ]
        ]
    ]
```

### Dependency Diagram

```mermaid
dependencyDiagram
    direction TB
    component "BlazorMAS" [
        component "Components" [
            component "Pages" [
                component "Weather.razor" [
                    component "LocationSearch.razor" [
                        component "DailyForecastCard.razor" [
                        ]
                    ]
                ]
            ]
        ]
    ]
    component "BlazorMAS.Domain" [
        component "Locations" [
            component "Location.cs" [
            ]
        ]
        component "WeatherForecasts" [
            component "WeatherForecast.cs" [
            ]
        ]
    ]
    component "BlazorMAS.Application" [
        component "Locations" [
            component "ILocationSearchService.cs" [
            ]
        ]
        component "WeatherForecasts" [
            component "IWeatherForecastService.cs" [
            ]
        ]
    ]
    component "BlazorMAS.Infrastructure" [
        component "OpenMeteo" [
            component "OpenMeteoLocationProvider.cs" [
            ]
        ]
        component "WeatherForecasts" [
            component "CachingWeatherForecastProvider.cs" [
            ]
        ]
    ]
```

## Related Documentation

- [README](./README.md)
- [Decisions](./decisions.md)
- [Obstacles](./obstacles.md)
- [Requirements](./requirements.md)
- [Plan](./plan.md)
