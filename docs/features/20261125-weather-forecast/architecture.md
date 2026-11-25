---
type: architecture
plan_id: 20261125-weather-forecast
pbi: ""
feature: Wetter-Prognose auf der Weather-Seite
status: complete
created: 2026-11-25
updated: 2026-11-25
tags: [feature, blazor, weather-forecast, location, weather-condition, sun-protection-advice]
related: [README.md, decisions.md, plan.md, requirements.md]
---

# Architecture — Wetter-Prognose

## Schichten: Entscheidung D1

Das Feature führt **keine** Layer-Projekte ein. Alle Artefakte liegen im UI-Projekt `BlazorMAS`;
die Schichten sind Ordner. Die DDD-Begriffe aus dem Glossary bleiben die Namens-Norm für Code und
Tests. Begründung: [Decisions → D1](./decisions.md).

| Schicht (Ordner) | Verantwortung |
|---|---|
| `BlazorMAS/Weather/` | `Location`, `WeatherForecast`, `DailyWeather`, `WeatherCondition`, `SunProtectionAdvice`, `WeatherServiceException` — nur `System`-Abhängigkeiten |
| `BlazorMAS/Services/` | Ports (`IGeocodingService`, `IWeatherApi`), Application-Logik (`LocationSearchService`, `WeatherForecastService`, `WeatherCache`), HTTP-Adapter (`GeocodingService`, `OpenMeteoWeatherApi`, `RateLimitedHandler`) |
| `BlazorMAS/Program.cs` | Kompositionswurzel: benannte HttpClients (Timeout 10 s), `AddMemoryCache()`, `RateLimitedHandler` |
| `BlazorMAS/Components/Pages/Weather.razor`, `Components/Weather/` | Seite, `LocationSearch`, `ForecastDayCard` — Interactive Server |
| `BlazorMAS.Tests/` | MSTest, hand-written Fakes in `Fakes/`; keine bUnit-, keine HTTP-Integrationstests |

Kein `DbContext`, keine SQLite-Datei, keine Migration. Prognosedaten sind flüchtig im `IMemoryCache`.

## Key Domain Entities

| Entity / VO / Enum | Datei | Hinweis |
|---|---|---|
| `Location` | [Location.cs](../../../BlazorMAS/Weather/Location.cs) | Value Object (Record): Name, Region/Land, Postleitzahl, Breite/Länge; identifiziert den Wetterabruf eindeutig |
| `WeatherCondition` | [WeatherCondition.cs](../../../BlazorMAS/Weather/WeatherCondition.cs) | Enum + Mapping WMO-Code → `SymbolPath()`/`Description()`; `WeatherIcons.BASE_URL = "/img/weather/"` |
| `WeatherForecast` | [WeatherForecast.cs](../../../BlazorMAS/Weather/WeatherForecast.cs) | Aggregat Root für einen `Location`: heutiger Tag + 4 Folgetage |
| `DailyWeather` | [DailyWeather.cs](../../../BlazorMAS/Weather/DailyWeather.cs) | Entity: Datum, Min/Max °C, Bewölkungsgrad, Wind-/Böenspitze, UV-Index |
| `SunProtectionAdvice` | [SunProtectionAdvice.cs](../../../BlazorMAS/Weather/SunProtectionAdvice.cs) | Value Object + `SunProtectionLevel`: aus `UvIndexMax` abgeleitete Stufe und deutscher Text |
| `WeatherServiceException` | [WeatherServiceException.cs](../../../BlazorMAS/Weather/WeatherServiceException.cs) | Domain Exception: Ort nicht gefunden, API nicht erreichbar, ungültige Eingabe, Rate-Limit |

## Komponenten

```mermaid
flowchart LR
  UI["Weather.razor (Interactive Server)"] --> LS["LocationSearch.razor"]
  UI --> FC["ForecastDayCard.razor"]
  LS --> LSS["LocationSearchService"]
  UI --> WC["WeatherCache"]
  WC --> WFS["WeatherForecastService"]
  LSS --> IG[("IGeocodingService")]
  WFS --> IW[("IWeatherApi")]
  IG --> GEO["GeocodingService"]
  IW --> OMA["OpenMeteoWeatherApi"]
  GEO --> RLH["RateLimitedHandler"]
  OMA --> RLH
  RLH --> OM["Open-Meteo Geocoding + Forecast (HTTPS, 10 s)"]
  WC --> MC["IMemoryCache, TTL 10 min"]
```

## Abhängigkeitsregel

```mermaid
flowchart TD
  UI["UI: Components/"] --> APP["Application: Services/ (Ports + Logik)"]
  APP --> DOM["Domain: Weather/"]
  INFRA["Infrastructure: Services/ HTTP-Adapter + Program.cs"] -.->|implementiert Ports| APP
  INFRA --> DOM
```

- Komponenten injizieren ausschließlich Application-Dienste (`LocationSearchService`, `WeatherCache`) —
  nie `HttpClient`, `IWeatherApi` oder `IGeocodingService` direkt.
- `Weather/` referenziert nur `System`; die HTTP-Adapter zeigen nach außen und werden in `Program.cs` verdrahtet.
- `RateLimitedHandler` ist `transient` registriert (`IHttpClientFactory` erlaubt keine wiederverwendeten
  `DelegatingHandler`), der `FixedWindowRateLimiter` darin ist statisch/prozessweit.

## Fluss UC-02 / UC-03

```mermaid
sequenceDiagram
  participant U as Anonymous User
  participant P as Weather.razor
  participant C as WeatherCache
  participant S as WeatherForecastService
  participant A as OpenMeteoWeatherApi
  U->>P: Location ausgewählt
  P->>C: GetOrLoadAsync(location)
  alt Cache-Treffer (Key (nameof(WeatherCache), location), TTL 10 min)
    C-->>P: WeatherForecast
  else Miss
    C->>S: LoadForecastAsync(location)
    S->>A: IWeatherApi (Parameter, timezone=auto, 5 Tage)
    A-->>S: JSON → OpenMeteoResponse
    S-->>C: WeatherForecast + SunProtectionAdvice je Tag
  end
  P-->>U: 5 Tageskarten (vollständiger Austausch bei Ortswechsel)
```

Fehlerpfad EC-02a: `WeatherServiceException` (HTTP-Fehler, Timeout, ungültige Antwort, erschöpftes
Rate-Limit) wird als fester Fehlertext mit „Erneut versuchen" gerendert; Fehler werden nicht gecacht.

## Externe Abhängigkeiten

- Open-Meteo Forecast (`api.open-meteo.com`) und Geocoding (`geocoding-api.open-meteo.com`), ohne
  API-Key, HTTPS, Timeout 10 s; Host/Pfad sind Konstanten, der Suchbegriff wird `Uri.EscapeDataString`-kodiert.
- Ausgehende Aufrufe prozessweit begrenzt: `RateLimitedHandler`, 500 Permits/Fenster (1 min),
  Ablehnung mit Wetter-Fehlertext.
- Icons: Material Design Icons `@mdi/svg@7.4.47` (CC-BY 4.0), 11 SVGs self-hosted unter
  `BlazorMAS/wwwroot/img/weather/`; Fallback `wwwroot/img/weather-unknown.svg` + Text „unbekannt".
  Attribution im UI-Footer (Open-Meteo, Material Design Icons, CC-BY 4.0).
