---
type: plan
plan_id: 20261125-weather-forecast
pbi: ""
feature: Wetter-Prognose auf der Weather-Seite
status: complete
created: 2026-11-25
updated: 2026-11-25
archived: true
archived_date: 2026-11-25
tags: [feature, blazor, weather-forecast, location, weather-condition, sun-protection-advice]
related: [README.md, architecture.md, requirements.md]
---

# Implementation Plan — 20261125-weather-forecast
date: 2026-11-25
requirements: ./requirements.md

> **Architektur-Hinweis (Entscheidung D1):** Es entstehen **keine** Layer-Projekte
> `BlazorMAS.Domain` / `.Application` / `.Infrastructure`. Alle Artefakte liegen im UI-Projekt
> `BlazorMAS`. Die Layer-Abschnitte beschreiben deshalb **Ordner im UI-Projekt**:
> `domain` = `BlazorMAS/Weather/` (Modelle, Enums, Exceptions) · `application` =
> `BlazorMAS/Services/` (Dienst-Schnittstellen, Such-/Mapping-/Cache-Logik) · `infrastructure` =
> `BlazorMAS/Services/` (HTTP-Dienste) + `BlazorMAS/Program.cs` (DI-Wire-up) · `ui` =
> `BlazorMAS/Components/Pages|Weather/` · `tests` = `BlazorMAS.Tests/`.
> Die Glossar-Begriffe bleiben die Namens-Norm für Code und Tests.

## Tech Stack
- Language: C# 14 (.NET 10), `Nullable` + `ImplicitUsings` enabled
- Architecture: Vertical Slices im UI-Projekt (D1) — schmale, per DI registrierte Dienste
- Patterns: Application-Service + schmaler HTTP-Port (Fake-bar), In-Memory-Cache, Value-Object-Records
- HTTP/Data: `IHttpClientFactory` (`AddHttpClient`, Timeout 10 s), `System.Text.Json`,
  `Microsoft.Extensions.Caching.Memory` — nur `Microsoft.*`/`System.*`
- Frontend: Blazor Web App, Interactive Server render mode, Bootstrap; Symbole als SVG-CDN-Links
  (`open-meteo/icons` via jsDelivr), kein npm/JS-Paket
- Testing: MSTest in `BlazorMAS.Tests` — **keine** bUnit-Tests, **keine** `HttpMessageHandler`-Tests,
  handgeschriebene Fakes in `BlazorMAS.Tests/Fakes/`
- Principles: Clean Code, SOLID, KISS

## Repo-Bestand (geprüft)
- `BlazorMAS.slnx` enthält **nur** `BlazorMAS/BlazorMAS.csproj`.
- `BlazorMAS.Tests/` existiert als Ordner (nur `bin/`, `obj/`, `TestResults/`) — **ohne `.csproj`
  und ohne Quellen**. → Slice `S00-setup` richtet das MSTest-Projekt ein und nimmt es in die
  Solution auf. Ohne S00 ist kein Test ausführbar.
- `BlazorMAS/Components/Pages/Weather.razor` existiert (Zufallsdaten, `[StreamRendering]`) und wird
  in S05 ersetzt. NavMenu-Eintrag `weather` existiert bereits → keine NavMenu-Änderung.
- `.github/scripts/` ist leer → `Expand-SliceContext.ps1` (Step 5c) fehlt im Repo.

## Slices

### - [x] S00-setup — Testprojekt-Grundlage (Wave 1)
Slice-Datei: `docs/_work/slices/S00-setup.md`
Derived from: — (Infrastruktur, kein UC)
Dependencies: none
Size: 2 files (tests 2), 0 tests
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|---|---|---|---|
| tests | MSTest-Projekt + Solution-Aufnahme | `BlazorMAS.Tests/BlazorMAS.Tests.csproj` (new), `BlazorMAS.slnx` (change) | Repo-Konvention |

### - [x] S01-wx-model — WeatherCondition, Location, WeatherServiceException (Wave 1)
Slice-Datei: `docs/_work/slices/S01-wx-model.md`
Derived from: UC-02 (Modell-Fundament, Schritt 2)
Dependencies: none
Size: 5 files (domain 4, tests 1), 1 abgeleiteter Mapping-Test
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|---|---|---|---|
| domain | `Location` (VO), `WeatherCondition` (enum + Symbol-/Text-Mapping, `WeatherIcons.BASE_URL`), `WeatherServiceException`, Fallback-SVG | `BlazorMAS/Weather/Location.cs`, `BlazorMAS/Weather/WeatherCondition.cs`, `BlazorMAS/Weather/WeatherServiceException.cs`, `BlazorMAS/wwwroot/img/weather-unknown.svg` | DDD Glossary |
| tests | WMO-Code → Symbol/Text (aus UC-02 abgeleitet, Naming-Regel) | `BlazorMAS.Tests/Weather/WeatherConditionTests.cs` | UC-02 |

### - [x] S02-search-location — UC-01 SearchLocation (Wave 2)
Slice-Datei: `docs/_work/slices/S02-search-location.md`
Derived from: UC-01, EC-01a
Dependencies: S00-setup, S01-wx-model
Size: 7 files (application 2, infrastructure 2, ui 1, tests 2), 2 tests
Security-sensitive: **yes** — Freitext geht in eine externe URL (URL-Encoding/Injection), keine personenbezogenen Daten → Review nach Implementierung

| Layer | Artefact | Files (exact paths) | Naming Source |
|---|---|---|---|
| application | `IGeocodingService` (Port), `LocationSearchService` (Trim, `MIN_LENGTH=2`, `MAX_RESULTS=10`) | `BlazorMAS/Services/IGeocodingService.cs`, `BlazorMAS/Services/LocationSearchService.cs` | UC-01 |
| infrastructure | `GeocodingService` (HTTP + JSON → `Location`), DI + `AddHttpClient` | `BlazorMAS/Services/GeocodingService.cs`, `BlazorMAS/Program.cs` (change) | UC-01 Schritt 4 |
| ui | `LocationSearch` (Suchfeld, 300 ms Debounce, Abbruch, Dropdown, Tastatur) | `BlazorMAS/Components/Weather/LocationSearch.razor` | UC-01 |
| tests | UC-01 Happy Path, EC-01a + `FakeGeocodingService` | `BlazorMAS.Tests/Services/LocationSearchServiceTests.cs`, `BlazorMAS.Tests/Fakes/FakeGeocodingService.cs` | UC-01, EC-01a |

### - [x] S03-load-forecast — UC-02 LoadWeatherForecast: Aggregat + Mapping (Wave 2)
Slice-Datei: `docs/_work/slices/S03-load-forecast.md`
Derived from: UC-02 (Schritte 1–4, ohne Cache/Rendering), EC-02a
Dependencies: S00-setup, S01-wx-model
Size: 9 files (domain 2, application 3, infrastructure 2, tests 2), 3 tests
Security-sensitive: **yes** — ausgehender HTTPS-Aufruf zu open-meteo.com mit nutzer gewählten Koordinaten → Review nach Implementierung

| Layer | Artefact | Files (exact paths) | Naming Source |
|---|---|---|---|
| domain | `WeatherForecast` (Aggregate Root), `DailyWeather` (Entity) | `BlazorMAS/Weather/WeatherForecast.cs`, `BlazorMAS/Weather/DailyWeather.cs` | DDD Glossary |
| application | `IWeatherApi` (Port), `OpenMeteoResponse` (JSON-DTOs), `WeatherForecastService` (URL-Parameter + Mapping) | `BlazorMAS/Services/IWeatherApi.cs`, `BlazorMAS/Services/OpenMeteoResponse.cs`, `BlazorMAS/Services/WeatherForecastService.cs` | UC-02 Schritt 1–3 |
| infrastructure | `OpenMeteoWeatherApi` (HTTP, Timeout 10 s), DI in `Program.cs` | `BlazorMAS/Services/OpenMeteoWeatherApi.cs`, `BlazorMAS/Program.cs` (change) | UC-02 Schritt 1 |
| tests | UC-02 Happy Path, EC-02a, MAPPING + `FakeWeatherApi` | `BlazorMAS.Tests/Services/WeatherForecastServiceTests.cs`, `BlazorMAS.Tests/Fakes/FakeWeatherApi.cs` | UC-02, EC-02a |

### - [x] S04-sun-advice — UC-04 DeriveSunProtectionAdvice (Wave 2)
Slice-Datei: `docs/_work/slices/S04-sun-advice.md`
Derived from: UC-04 (Klassifikation 0–2 / 3–5 / 6–7 / 8–10 / 11+)
Dependencies: S00-setup
Size: 2 files (domain 1, tests 1), 2 tests
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|---|---|---|---|
| domain | `SunProtectionAdvice` (VO) + `SunProtectionLevel` (enum, deutsche Texte) | `BlazorMAS/Weather/SunProtectionAdvice.cs` | DDD Glossary |
| tests | UC-04 Happy Path (UV 5), BOUNDARY (2/3/5/6/7/8/10/11) | `BlazorMAS.Tests/Weather/SunProtectionAdviceTests.cs` | UC-04 |

### - [x] S05-forecast-display — UC-02 LoadWeatherForecast: Anzeige (Wave 3)
Slice-Datei: `docs/_work/slices/S05-forecast-display.md`
Derived from: UC-02 (Schritt 6), UC-04 (Schritt 3), EC-02a (UI-Fehlerpfad)
Dependencies: S02-search-location, S03-load-forecast, S04-sun-advice
Size: 3 files (ui 3), 0 tests (keine bUnit-Tests vereinbart)
Security-sensitive: **yes** — öffentliche Seite rendert nutzer gewählte Freitext-/Ortsdaten; Attribution enthalten → Review nach Implementierung

| Layer | Artefact | Files (exact paths) | Naming Source |
|---|---|---|---|
| ui | `Weather.razor` neu (InteractiveServer, Suche + Karten + Fehler/"Erneut versuchen" + Attribution), `ForecastDayCard` (Tageskarte), `@using` | `BlazorMAS/Components/Pages/Weather.razor` (change), `BlazorMAS/Components/Weather/ForecastDayCard.razor`, `BlazorMAS/Components/_Imports.razor` (change) | UC-02 Schritt 6 |

### - [x] S06-change-location — UC-03 ChangeLocation (Wave 4)
Slice-Datei: `docs/_work/slices/S06-change-location.md`
Derived from: UC-03, EC-02a (Fehler werden nicht gecacht)
Dependencies: S03-load-forecast, S05-forecast-display
Size: 4 files (application 1, infrastructure 1, ui 1, tests 1), 2 tests
Security-sensitive: no

| Layer | Artefact | Files (exact paths) | Naming Source |
|---|---|---|---|
| application | `WeatherCache.GetOrLoadAsync` (`IMemoryCache`, TTL 10 min, Key = `Location`-Record) | `BlazorMAS/Services/WeatherCache.cs` | UC-03 Schritt 2–3 |
| infrastructure | `AddMemoryCache()` + `AddScoped<WeatherCache>()` | `BlazorMAS/Program.cs` (change) | UC-03 |
| ui | `Weather.razor` nutzt `WeatherCache`, vollständiger Austausch bei Ortswechsel | `BlazorMAS/Components/Pages/Weather.razor` (change) | UC-03 Schritt 4 |
| tests | UC-03 Happy Path, CACHE HIT (Aufrufzähler im Fake) | `BlazorMAS.Tests/Services/WeatherCacheTests.cs` | UC-03 |

## Coverage-Prüfung
| Anforderung | Abgedeckt in |
|---|---|
| UC-01 SearchLocation | S02 (Implementierung + Tests) |
| UC-02 LoadWeatherForecast | S01 (Modell) → S03 (Abruf/Mapping + Tests) → S05 (Anzeige) |
| UC-03 ChangeLocation | S06 (Implementierung + Tests) |
| UC-04 DeriveSunProtectionAdvice | S04 (Ableitung + Tests) → S05 (Rendern) |
| EC-01a | S02 (Test-Layer) |
| EC-02a | S03 (Test-Layer) · UI-Fehlerpfad in S05/S06 |
| Attribution / Symbole / Fallback | S01 (Asset + `BASE_URL`), S05 (sichtbarer Hinweis) |

## Dependency Graph
```
Wave 1: S00-setup (Testprojekt)   S01-wx-model (Location, WeatherCondition, Exception)
Wave 2: S02-search-location  ← S00, S01
        S03-load-forecast    ← S00, S01
        S04-sun-advice       ← S00
Wave 3: S05-forecast-display ← S02, S03, S04
Wave 4: S06-change-location  ← S03, S05
```
Keine zyklischen Abhängigkeiten. Reihenfolge der Umsetzung: S00 → S01 → S02 → S03 → S04 → S05 → S06.

## Size Overview
| Slice | Files | Tests | Skeleton chars | Critical chars | TODOs | Within limits |
|-------|-------|-------|----------------|----------------|-------|---------------|
| S00-setup | 2 | 0 | 0 | 0 | 0 | ✅ |
| S01-wx-model | 5 | 1 | 1 202 | 0 | 3 | ✅ |
| S02-search-location | 7 | 2 | 1 252 | 758 | 3 | ✅ |
| S03-load-forecast | 9 | 3 | 1 489 | 646 | 2 | ✅ |
| S04-sun-advice | 2 | 2 | 364 | 0 | 1 | ✅ |
| S05-forecast-display | 3 | 0 | 636 | 562 | 2 | ✅ |
| S06-change-location | 4 | 2 | 503 | 220 | 1 | ✅ |

Limits: ≤ 1 Aggregat-Root (nur S03), ≤ 2 Service-Methoden pro Slice, ≤ 1 Page + 1 Component pro Slice,
≤ 5 Tests, ≤ 10 Dateien, ≤ 4 Dateien pro Layer-Schritt, Skeleton ≤ 1 500 / Critical ≤ 1 000 Zeichen —
alle eingehalten.

## Review Batches
| Batch | Slices | Reason |
|-------|--------|--------|
| R1 | S00-setup, S01-wx-model, S02-search-location | Testprojekt + Fundament-Typen `Location`/`WeatherCondition` + Suche (ein Themenblock) |
| R2 | S03-load-forecast, S04-sun-advice | Aggregat `WeatherForecast`/`DailyWeather` + UV-Ableitung (Mapping & JSON) |
| R3 | S05-forecast-display, S06-change-location | Anzeige + Cache/Ortswechsel auf derselben Seite |

Sicherheits-Review (UC-01, UC-02, UC-02-Anzeige): einmal über alle Slices nach Abschluss, wie in
requirements.md vorgesehen.

## Offener Punkt für den Orchestrator
`.github/scripts/Expand-SliceContext.ps1` existiert nicht (`.github/scripts/` ist leer). Step 5c
(Kontextblöcke in die Slice-Dateien einfügen) kann daher nicht ausgeführt werden — die
`context:`-Zeilen sind gesetzt und bereit, sobald das Skript vorhanden ist.
