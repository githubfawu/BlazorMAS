---
type: plan
plan_id: 20261107-weather-forecast
feature: Weather Forecast
status: complete
created: 2026-11-07
updated: 2026-11-15
tags: [feature, blazor, weather-forecast, location]
related: [README.md, architecture.md, decisions.md, requirements.md]
archived: true
archived_date: 2026-11-15
---

# Implementation Plan — 20261107-weather-forecast
date: 2026-11-07
requirements: docs/_work/requirements.md

## Tech Stack
- Language: C# 14 (.NET 10)
- Architecture: Clean Architecture + DDD + Vertical Slices
- Patterns: Application services, provider interfaces (Application) implemented in Infrastructure, decorator for caching
- ORM: none — no persistence, no migrations (requirements: Database none)
- External: Open-Meteo Geocoding + Forecast API via typed `HttpClient` (`IHttpClientFactory`), `IMemoryCache` (10 min)
- Frontend: Blazor Web App (Interactive Server)
- Testing: MSTest (MSTest.Sdk) + bUnit (S09)
- Principles: Clean Code, SOLID, KISS

## Project Names (on-disk solution `BlazorMAS.slnx`)
| Project | Layer | Created in |
|---------|-------|------------|
| `BlazorMAS.Domain` | Domain | S00-setup |
| `BlazorMAS.Application` | Application | S00-setup |
| `BlazorMAS.Infrastructure` | Infrastructure (Open-Meteo clients, cache) | S00-setup |
| `BlazorMAS` | UI (existing) | — |
| `BlazorMAS.Application.Tests` | Tests | S01 |
| `BlazorMAS.Infrastructure.Tests` | Tests | S02 |
| `BlazorMAS.Domain.Tests` | Tests | S03 |
| `BlazorMAS.Tests` | UI tests (bUnit) | S09 |

Namespaces follow folders: `*.Locations`, `*.WeatherForecasts`, `BlazorMAS.Domain.Exceptions`, `BlazorMAS.Infrastructure.OpenMeteo`.

## Slices

- [x] S00-setup
- [x] S01-search-location
- [x] S02-search-location-ui
- [x] S03-sunscreen-recommendation
- [x] S04-forecast-values
- [x] S05-forecast-aggregate
- [x] S06-forecast-provider
- [x] S07-forecast-cache
- [x] S08-view-forecast-ui
- [x] S09-change-location

### S00-setup: Layer projects and composition root (Wave 1)
Derived from: — (setup) | Dependencies: none | Review batch: R1
Size: 9 files (Domain 1, Application 2, Infrastructure 2, UI/solution 4), 0 tests
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain | project | `BlazorMAS.Domain/BlazorMAS.Domain.csproj` | — |
| Application | project, `AddApplication()` | `BlazorMAS.Application/BlazorMAS.Application.csproj`, `BlazorMAS.Application/DependencyInjection.cs` | repo convention |
| Infrastructure | project, `AddInfrastructure()` | `BlazorMAS.Infrastructure/BlazorMAS.Infrastructure.csproj`, `BlazorMAS.Infrastructure/DependencyInjection.cs` | repo convention |
| UI | references, DI calls, solution, test runner | `BlazorMAS/BlazorMAS.csproj` (change), `BlazorMAS/Program.cs` (change), `BlazorMAS.slnx` (change), `global.json` (new) | — |
| Tests | — | — | — |

### S01-search-location: UC-01 SearchLocation — query + service (Wave 2)
Derived from: UC-01, EC-01a, EC-01b | Dependencies: S00 | Review batch: R1
Size: 9 files (Domain 2, Application 4, Tests 3), 4 tests
Security-sensitive: yes — user free text (length limit, no logging of search text)

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain | Location (VO), LocationQuery (VO) | `BlazorMAS.Domain/Locations/Location.cs`, `.../LocationQuery.cs` | DDD Glossary |
| Application | ILocationProvider, ILocationSearchService.SearchLocationAsync, LocationSearchService | `BlazorMAS.Application/Locations/ILocationProvider.cs`, `.../ILocationSearchService.cs`, `.../LocationSearchService.cs`, `BlazorMAS.Application/DependencyInjection.cs` (change) | UC-01 |
| Infrastructure | — | — | — |
| UI | — (S02) | — | — |
| Tests | UC-01 ×2, EC-01a, EC-01b | `BlazorMAS.Application.Tests/BlazorMAS.Application.Tests.csproj`, `.../Locations/LocationSearchServiceTests.cs`, `BlazorMAS.slnx` (change) | UC/EC IDs |

### S02-search-location-ui: UC-01 SearchLocation — Open-Meteo geocoding + search UI (Wave 3)
Derived from: UC-01, EC-01b, EC-01c, EC-01d | Dependencies: S01 | Review batch: R1
Size: 9 files (Domain 1, Infrastructure 2, UI 3, Tests 3), 2 tests
Security-sensitive: yes — free text to external API (URL encoding, HTTPS, timeout, response validation)

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain | WeatherProviderUnavailableException | `BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` | DDD Glossary |
| Application | — | — | — |
| Infrastructure | OpenMeteoLocationProvider (typed client) | `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs`, `BlazorMAS.Infrastructure/DependencyInjection.cs` (change) | Glossary + provider |
| UI | LocationSearch component (debounce), Weather page (template replaced) | `BlazorMAS/Components/Weather/LocationSearch.razor`, `BlazorMAS/Components/Pages/Weather.razor` (change), `BlazorMAS/Components/_Imports.razor` (change) | UC-01 |
| Tests | EC-01c, EC-01d | `BlazorMAS.Infrastructure.Tests/BlazorMAS.Infrastructure.Tests.csproj`, `.../OpenMeteo/OpenMeteoLocationProviderTests.cs`, `BlazorMAS.slnx` (change) | UC/EC IDs |

### S03-sunscreen-recommendation: UC-04 ShowSunscreenRecommendation — domain (Wave 2)
Derived from: UC-04, EC-04a, EC-04b, EC-04c | Dependencies: S00 | Review batch: R2
Size: 6 files (Domain 3, Tests 3), 4 tests
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain | UvIndex (VO), UvRiskLevel (enum), SunscreenRecommendation (VO) | `BlazorMAS.Domain/WeatherForecasts/UvIndex.cs`, `.../UvRiskLevel.cs`, `.../SunscreenRecommendation.cs` | DDD Glossary |
| Application | — | — | — |
| Infrastructure | — | — | — |
| UI | — (rendered by DailyForecastCard in S08) | — | — |
| Tests | UC-04, EC-04a, EC-04b, EC-04c | `BlazorMAS.Domain.Tests/BlazorMAS.Domain.Tests.csproj`, `.../WeatherForecasts/SunscreenRecommendationTests.cs`, `BlazorMAS.slnx` (change) | UC/EC IDs |

### S04-forecast-values: UC-02 ViewForecast — value objects (Wave 3)
Derived from: UC-02 (cloud) | Dependencies: S03 (test project) | Review batch: R2
Size: 5 files (Domain 4, Tests 1), 1 test
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain | Temperature, WindSpeed, CloudCover (VOs), CloudCoverLevel (enum) | `BlazorMAS.Domain/WeatherForecasts/Temperature.cs`, `.../WindSpeed.cs`, `.../CloudCover.cs`, `.../CloudCoverLevel.cs` | DDD Glossary |
| Application / Infrastructure / UI | — | — | — |
| Tests | UC-02 (cloud) | `BlazorMAS.Domain.Tests/WeatherForecasts/CloudCoverTests.cs` | UC ID |

### S05-forecast-aggregate: UC-02 ViewForecast — aggregate (Wave 4)
Derived from: UC-02 (wind), EC-02b | Dependencies: S01, S03, S04 | Review batch: R2
Size: 4 files (Domain 3, Tests 1), 2 tests
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain | WeatherForecast (AR), DailyForecast (entity), CurrentConditions (VO) | `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs`, `.../DailyForecast.cs`, `.../CurrentConditions.cs` | DDD Glossary |
| Application / Infrastructure / UI | — | — | — |
| Tests | UC-02 (wind), EC-02b | `BlazorMAS.Domain.Tests/WeatherForecasts/DailyForecastTests.cs` | UC/EC IDs |

### S06-forecast-provider: UC-02 ViewForecast — service + Open-Meteo forecast (Wave 5)
Derived from: UC-02 (happy, today), EC-02a | Dependencies: S02, S05 | Review batch: R3
Size: 7 files (Application 4, Infrastructure 2, Tests 1), 3 tests
Security-sensitive: yes — outbound HTTP (HTTPS, timeout, response validation, culture-safe coordinates)

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Domain | — | — | — |
| Application | IWeatherForecastProvider, IWeatherForecastService.ViewForecastAsync, WeatherForecastService | `BlazorMAS.Application/WeatherForecasts/IWeatherForecastProvider.cs`, `.../IWeatherForecastService.cs`, `.../WeatherForecastService.cs`, `BlazorMAS.Application/DependencyInjection.cs` (change) | UC-02 |
| Infrastructure | OpenMeteoWeatherForecastProvider (typed client) | `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs`, `BlazorMAS.Infrastructure/DependencyInjection.cs` (change) | Glossary + provider |
| UI | — (S08) | — | — |
| Tests | UC-02 (happy), UC-02 (today), EC-02a | `BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoWeatherForecastProviderTests.cs` | UC/EC IDs |

### S07-forecast-cache: UC-02 ViewForecast — server-side cache (Wave 6)
Derived from: EC-02c, EC-02d | Dependencies: S06 | Review batch: R3
Size: 3 files (Infrastructure 2, Tests 1), 2 tests
Security-sensitive: yes — cache key from validated coordinates

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| Infrastructure | CachingWeatherForecastProvider (decorator, `IMemoryCache`, `TimeProvider`) | `BlazorMAS.Infrastructure/WeatherForecasts/CachingWeatherForecastProvider.cs`, `BlazorMAS.Infrastructure/DependencyInjection.cs` (change) | Glossary + pattern |
| Domain / Application / UI | — | — | — |
| Tests | EC-02c, EC-02d | `BlazorMAS.Infrastructure.Tests/WeatherForecasts/CachingWeatherForecastProviderTests.cs` | EC IDs |

### S08-view-forecast-ui: UC-02 ViewForecast — page + day cards (Wave 6)
Derived from: UC-02, EC-02a (UI), EC-02b (UI); renders UC-04 output | Dependencies: S02, S06 | Review batch: R4
Size: 4 files (UI 4), 0 tests (UC-02 tests live in S04–S07)
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| UI | DailyForecastCard component, Weather page loads forecast, icons stylesheet | `BlazorMAS/Components/Weather/DailyForecastCard.razor`, `BlazorMAS/Components/Pages/Weather.razor` (change), `BlazorMAS/Components/App.razor` (change), `BlazorMAS/Components/_Imports.razor` (change) | DDD Glossary |
| Domain / Application / Infrastructure / Tests | — | — | — |

### S09-change-location: UC-03 ChangeLocation (Wave 7)
Derived from: UC-03, EC-03a, EC-03b | Dependencies: S08 | Review batch: R4
Size: 4 files (UI 1, Tests 3), 3 tests
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|-------|----------|---------------------|---------------|
| UI | latest-selection-wins, keep previous data on error | `BlazorMAS/Components/Pages/Weather.razor` (change) | UC-03 |
| Tests | UC-03, EC-03a, EC-03b (bUnit) | `BlazorMAS.Tests/BlazorMAS.Tests.csproj`, `BlazorMAS.Tests/Components/Pages/WeatherPageTests.cs`, `BlazorMAS.slnx` (change) | UC/EC IDs |

## Dependency Graph
```
Wave 1: S00-setup
Wave 2: S01-search-location (S00), S03-sunscreen-recommendation (S00)
Wave 3: S02-search-location-ui (S01), S04-forecast-values (S03)
Wave 4: S05-forecast-aggregate (S01, S03, S04)
Wave 5: S06-forecast-provider (S02, S05)
Wave 6: S07-forecast-cache (S06), S08-view-forecast-ui (S02, S06)
Wave 7: S09-change-location (S08)
```
Implementation order: S00 → S01 → S02 → S03 → S04 → S05 → S06 → S07 → S08 → S09.

## Coverage
| ID | Slice(s) |
|----|----------|
| UC-01 | S01, S02 |
| UC-02 | S04, S05, S06, S07, S08 |
| UC-03 | S09 |
| UC-04 | S03 (display in S08) |
| EC-01a, EC-01b | S01 (EC-01b hint in S02) |
| EC-01c, EC-01d | S02 |
| EC-02a | S06 (UI message S08) |
| EC-02b | S05 (UI "keine Angabe" S08) |
| EC-02c, EC-02d | S07 |
| EC-03a, EC-03b | S09 |
| EC-04a–c | S03 |

All 21 derived test names are assigned exactly once.

## Size Overview
| Slice | Files | Tests | Skeleton chars | Critical chars | TODOs | Within limits |
|-------|-------|-------|----------------|----------------|-------|---------------|
| S00-setup | 9 | 0 | 330 | 0 | 0 | ✅ (declarations only) |
| S01-search-location | 9 | 4 | 1 210 | 0 | 3 | ✅ |
| S02-search-location-ui | 9 | 2 | 1 180 | 985 | 2 | ✅ |
| S03-sunscreen-recommendation | 6 | 4 | 700 | 0 | 3 | ✅ |
| S04-forecast-values | 5 | 1 | 720 | 0 | 3 | ✅ |
| S05-forecast-aggregate | 4 | 2 | 1 290 | 0 | 3 | ✅ |
| S06-forecast-provider | 7 | 3 | 1 290 | 560 | 2 | ✅ |
| S07-forecast-cache | 3 | 2 | 710 | 560 | 1 | ✅ |
| S08-view-forecast-ui | 4 | 0 | 470 | 380 | 2 | ✅ |
| S09-change-location | 4 | 3 | 230 | 790 | 1 | ✅ |

## Review Batches
| Batch | Slices | Reason |
|-------|--------|--------|
| R1 | S00-setup, S01-search-location, S02-search-location-ui | setup + Location (UC-01) |
| R2 | S03-sunscreen-recommendation, S04-forecast-values, S05-forecast-aggregate | WeatherForecast domain model |
| R3 | S06-forecast-provider, S07-forecast-cache | WeatherForecast Application + Infrastructure |
| R4 | S08-view-forecast-ui, S09-change-location | Weather page UI |

Security review (UC-01, UC-02): once over all slices at the end; focus S01, S02, S06, S07.

## Open Points for the Human
1. **Bootstrap Icons missing:** `BlazorMAS/wwwroot/lib/bootstrap-icons/` contains only an empty `fonts/` folder, contrary to the requirements. Before S08, copy `bootstrap-icons.min.css` (into `lib/bootstrap-icons/`) and `bootstrap-icons.woff2`/`.woff` (into `lib/bootstrap-icons/fonts/`) from the official Bootstrap Icons release (MIT, no npm/NuGet).
2. **Context script missing:** `.github/scripts/Expand-SliceContext.ps1` does not exist. The `<!-- context:begin -->` blocks were written by the planner, copied word for word from `requirements.md`. Rerun the script once it exists.
3. `global.json` (S00) sets the `Microsoft.Testing.Platform` test runner, which MSTest.Sdk projects need for `dotnet test` on the .NET 10 SDK.
