---
tags: [feature, blazor]
---

# Architecture

## Key Domain Entities

| Entity | File | Notes |
|--------|-------|-------|
| Location | `BlazorMAS.Domain/Locations/Location.cs` | Value object representing a geographic location |
| LocationQuery | `BlazorMAS.Domain/Locations/LocationQuery.cs` | Value object for search queries |
| WeatherForecast | `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs` | Aggregate root for weather data |
| CurrentConditions | `BlazorMAS.Domain/WeatherForecasts/CurrentConditions.cs` | Value object for current weather |
| DailyForecast | `BlazorMAS.Domain/WeatherForecasts/DailyForecast.cs` | Entity for daily forecast data |
| Temperature | `BlazorMAS.Domain/WeatherForecasts/Temperature.cs` | Value object for temperature |
| WindSpeed | `BlazorMAS.Domain/WeatherForecasts/WindSpeed.cs` | Value object for wind speeds |
| CloudCover | `BlazorMAS.Domain/WeatherForecasts/CloudCover.cs` | Value object for cloud cover |
| CloudCoverLevel | `BlazorMAS.Domain/WeatherForecasts/CloudCoverLevel.cs` | Enum for cloud cover levels |
| UvIndex | `BlazorMAS.Domain/WeatherForecasts/UvIndex.cs` | Value object for UV index |
| UvRiskLevel | `BlazorMAS.Domain/WeatherForecasts/UvRiskLevel.cs` | Enum for UV risk levels |
| SunscreenRecommendation | `BlazorMAS.Domain/WeatherForecasts/SunscreenRecommendation.cs` | Value object for sunscreen recommendations |
| WeatherProviderUnavailableException | `BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` | Domain exception for provider issues |

## Component Diagram

```mermaid
graph TD
    A[UI Layer] --> B[Application Layer]
    B --> C[Domain Layer]
    B --> D[Infrastructure Layer]
    
    D --> E[Open-Meteo API]
    D --> F[Memory Cache]
```

## Dependency Rules

- UI layer depends on Application layer
- Application layer depends on Domain layer
- Infrastructure layer implements Application interfaces
- Domain layer has no dependencies