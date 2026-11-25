# Phase-5 Deferred Fixes — Infrastructure (HTTP-Client-Implementierungen)

plan_id: 20261125-weather-forecast
mode: fix
scope: BlazorMAS/Services/ (HTTP-Client-Implementierungen)
date: 2026-11-25

## Befunde

### R1-06 — GeocodingService.cs: Magic Strings → Konstanten
**Status: fixed**

- Konstanten ergänzt:
  - `private const string SEARCH_URL = "https://geocoding-api.open-meteo.com/v1/search";`
  - `private const string LANGUAGE = "de";`
- URL-Aufbau interpoliert jetzt `{SEARCH_URL}` und `{LANGUAGE}` statt der Literal-Abschnitte; `Uri.EscapeDataString`-Absicherung und `// SECURITY`-Kommentar unverändert.

### R2-07 — OpenMeteoWeatherApi.cs: Exception-Texte ins Deutsche
**Status: fixed**

Übersetzt, konsistent mit den deutschen Texten in `WeatherForecastService` ("Die Wetterprognose konnte nicht abgerufen werden.", "Die Antwort des Wetterdienstes enthält keine vollständigen Tageswerte."):

| alt | neu |
|---|---|
| "The weather service returned an empty response." | "Der Wetterdienst hat eine leere Antwort zurückgegeben." |
| "The weather service returned an error or an invalid response." | "Der Wetterdienst hat einen Fehler oder eine ungültige Antwort zurückgegeben." |
| "The weather service request timed out." | "Die Anfrage an den Wetterdienst hat das Zeitlimit überschritten." |

Hinweis: Die englischen Texte in `GeocodingService.cs` (drei Stellen) waren nicht Teil von R2-07 und wurden bewusst nicht geändert — ggf. Nachzug für einen Folgebefund.

### R2-10 — OpenMeteoWeatherApi.cs + OpenMeteoResponse.cs: ungenutzte current-Parameter/Felder
**Status: fixed**

Verifikation vor der Änderung (Suche über `WeatherCode|WindSpeed10m|\.Current`):
- `WeatherForecastService.LoadForecastAsync` liest aus `current` ausschließlich `response.Current?.Temperature2m` (L45); `MapDay` nutzt nur die `daily`-Arrays (`WeatherCode`/`WindSpeed10mMax` betreffen `OpenMeteoDaily`, nicht `OpenMeteoCurrent`). ✔ wie im Befund angenommen.
- `OpenMeteoCurrent.WeatherCode` und `OpenMeteoCurrent.WindSpeed10m` werden im Produktivcode nirgends gelesen.

Änderungen:
- URL: `"&current=temperature_2m,weather_code,wind_speed_10m"` → `"&current=temperature_2m"` (daily-Parameter unverändert).
- `OpenMeteoCurrent`: Felder `WeatherCode` und `WindSpeed10m` entfernt; nur `Temperature2m` bleibt.

## Build-Check

`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q` → ✅ 0 Fehler / 0 Warnungen, 1 Versuch.

## Caveat für Test-Projekt

Die Test-Fixtures setzen die entfernten Felder (nicht geändert, gemäß Auftrag "Keine Testdateien ändern"):
- `BlazorMAS.Tests/Services/WeatherForecastServiceTests.cs:50` — `new OpenMeteoCurrent { Temperature2m = 21.5, WeatherCode = 1, WindSpeed10m = 12.0 }`
- `BlazorMAS.Tests/Services/WeatherCacheTests.cs:47` — dito

`BlazorMAS.Tests` kompiliert daher erst wieder, wenn diese beiden Initializer auf `{ Temperature2m = 21.5 }` reduziert werden (reine Fixture-Anpassung, kein Testverhalten betroffen). Empfehlung: an test-fixer als Folgebefund.

## Files changed

- `BlazorMAS/Services/GeocodingService.cs`
- `BlazorMAS/Services/OpenMeteoWeatherApi.cs`
- `BlazorMAS/Services/OpenMeteoResponse.cs`

Blockers: none
