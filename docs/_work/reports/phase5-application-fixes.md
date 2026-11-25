---
plan_id: 20261125-weather-forecast
phase: phase5-deferred-fixes
mode: fix
layer: application
date: 2026-11-25
---

# Phase 5 Deferred Fixes — Application-Schicht (BlazorMAS/Services/)

✅ LAYER COMPLETE — phase5 / application (mode=fix)

## Issues

- **R2-06** (`BlazorMAS/Services/WeatherForecastService.cs`, `FetchAsync`): **fixed.**
  Der Catch-all `catch (Exception ex) when (ex is not WeatherServiceException and not OperationCanceledException)` wurde ersetzt durch
  `catch (Exception ex) when (ex is HttpRequestException or JsonException)`.
  - Die beiden bestehenden `OperationCanceledException`-Weiterleitungen sind unverändert erhalten (Timeout → `WeatherServiceException`, UI-Abbruch → Durchreichen).
  - HTTP- und JSON-Fehler ergeben weiterhin `WeatherServiceException` mit erhaltener `InnerException`.
  - Alle anderen Ausnahmen (Programmierfehler) werden unverändert durchgereicht.
  - Hinweis: `catch (HttpRequestException or JsonException ex)` (Pattern-Catch, C# 14) wurde versucht, vom Compiler dieser SDK-Version nicht akzeptiert (CS1026/CS1514) — stattdessen `when`-Filter mit Iso-Pattern. `using System.Text.Json;` ergänzt. XML-Doku der Methode an das neue Verhalten angepasst.
- **R3-11** (`BlazorMAS/Services/WeatherCache.cs`): **fixed.**
  Cache-Key ist jetzt ein lokales Tuple `var cacheKey = (nameof(WeatherCache), location);`, das konsistent in `TryGetValue` und `Set` verwendet wird. XML-Doku der Methode und Inline-Kommentar angepasst (Namens-Präfix trennt den Schlüsselraum, Location-Record liefert Value Equality). Bestehende Tests (wertgleiche Record-Instanzen als Key) bleiben gültig, da Tuple-Equality die Record-Equality des Location-Bestandteils nutzt.

## Dateien

- Geändert: `BlazorMAS/Services/WeatherForecastService.cs`, `BlazorMAS/Services/WeatherCache.cs`
- Testdateien: keine geändert.

## Build check

`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q` — ✅ 0 Fehler / 0 Warnungen nach 3 Builds (Build 1: Syntaxfehler im Pattern-Catch, Build 2: erfolgreich, Build 3: Exit-Code 0 bestätigt).

## Blockers

none
