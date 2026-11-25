# Phase 5 — Testseitige Deferred-Fixes (unit-tester-blazor)

plan_id: 20261125-weather-forecast
Date: 2026-11-25
Scope: Testschicht (`BlazorMAS.Tests/`) — nur testseitige Deferred-Fixes, kein Produktivcode

## Changes

| # | Issue | Datei | Änderung |
|---|-------|-------|----------|
| 1 | R2-10-Folge | `BlazorMAS.Tests/Services/WeatherForecastServiceTests.cs:50`, `BlazorMAS.Tests/Services/WeatherCacheTests.cs:47` | `OpenMeteoCurrent`-Fixture auf `{ Temperature2m = 21.5 }` reduziert (entfernte Felder `WeatherCode`/`WindSpeed10m`) |
| 2 | R2-11 | `BlazorMAS.Tests/Weather/SunProtectionAdviceTests.cs` | Neuer Test `SunProtectionAdvice_UC04_Derive_WithNaN_ReturnsNull` (separat, da `double.NaN` kein Attribut-Argument für `DataRow` ist) |
| 3 | R3-01 | `BlazorMAS.Tests/Services/WeatherCacheTests.cs` | Neuer Test `WeatherCache_UC03_GetOrLoadAsync_WithDifferentLocation_LoadsNewForecast` — Berlin dann Hamburg: `_api.Calls.Count == 2`, Calls je Ort zugeordnet, `AreNotSame(first, second)`; Record-Equality des Tuple-Keys `(nameof(WeatherCache), location)` bleibt validiert |
| 4 | R3-07 | `BlazorMAS.Tests/Services/WeatherCacheTests.cs` | Umbenannt: `WeatherCache_UC03_GetOrLoadAsync_AfterError_DoesNotCacheAndRetriesApi` → `WeatherCache_EC02a_WhenLoadFails_DoesNotCacheAndRetryHitsApi` (Inhalt unverändert) |
| 5 | R3-11b | `BlazorMAS.Tests/Services/WeatherCacheTests.cs` | `MemoryCache` in Feld `_cache`, `Dispose()` in `[TestCleanup]` |

## Vollständige Regression

```
dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj --nologo -v q --logger "console;verbosity=minimal"
```

```
Bestanden! : Fehler: 0, erfolgreich: 88, übersprungen: 0, gesamt: 88 - BlazorMAS.Tests.dll (net10.0)
```

Erwartet 86 + 2 neue = 88 — erfüllt.

## Results

✅ TESTS COMPLETE — phase5 (deferred test fixes)

Results: 88/88 passed  |  0 failed  |  0 skipped
Ready for reviewer-blazor.
