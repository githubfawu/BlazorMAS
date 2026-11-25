# S06-change-location — UC-03 ChangeLocation (In-Memory-Cache)
plan_id: 20261125-weather-forecast | wave: 4 | review batch: R3 | depends on: S03-load-forecast, S05-forecast-display | security-sensitive: no — nur Cache-Zugriff, keine neuen externen Aufrufe
context: UC-03 | EC-02a | WeatherForecast, Location, WeatherServiceException | tests: UC-03
skeleton: 503 chars | critical: 220 chars | TODOs: 1

## Scope
Vollständiger UC-03: Cache-Schicht (10 min pro `Location`) vor dem Laden und Umschalten der Anzeige
auf einen anderen `Location`. Das Laden selbst bleibt bei `WeatherForecastService` aus S03.

## Decisions
1. Eigener Dienst `WeatherCache` (Anwendungsschicht) mit genau einer Methode
   `GetOrLoadAsync(Location, ct)`; er kombiniert `IMemoryCache` und `WeatherForecastService`.
   `WeatherForecastService` bleibt ohne Cache (Mapping-Tests aus S03 bleiben unverändert gültig).
2. Cache-Key: der `Location`-Record selbst (Record-Value-Equality ergibt stabil gleichen Key für
   denselben Ort). TTL: `AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)`.
3. Fehler werden nie gecacht (EC-02a): nur ein erfolgreich geladener `WeatherForecast` kommt in den
   Cache. "Erneut versuchen" ruft dieselbe Methode — ohne Force-Refresh-Parameter.
4. Kein `TimeProvider`: das Ablauf-Verhalten (10 min) wird nicht getestet, nur Cache-Treffer
   (UC-03) und Nicht-Cachieren nach Fehler.
5. DI in `Program.cs`: `AddMemoryCache()` + `AddScoped<WeatherCache>()`.
6. UI: `Weather.razor` injiziert statt `WeatherForecastService` den `WeatherCache` und ersetzt bei
   Erfolg `_selected` und `_forecast` vollständig (UC-03 Schritt 4) — alte Daten des Vorortes weg.

## Files per Layer
- application: `BlazorMAS/Services/WeatherCache.cs` (new)
- infrastructure: `BlazorMAS/Program.cs` (change: AddMemoryCache + WeatherCache)
- ui: `BlazorMAS/Components/Pages/Weather.razor` (change: nutzt WeatherCache, vollständiger Austausch)
- tests: `BlazorMAS.Tests/Services/WeatherCacheTests.cs` (new)

## Reference (one existing file per layer to copy the pattern from)
- application: `BlazorMAS/Services/LocationSearchService.cs` (S02 — schmaler Dienst mit Abhängigkeit) | infrastructure: `BlazorMAS/Program.cs` (eigene Registrierungen aus S02/S03) | ui: `BlazorMAS/Components/Pages/Weather.razor` (S05) | tests: `BlazorMAS.Tests/Services/WeatherForecastServiceTests.cs` (S03)

## Uses (real files from earlier slices — paths only)
- S01: `BlazorMAS/Weather/Location.cs` (Location — Cache-Key)
- S03: `BlazorMAS/Services/WeatherForecastService.cs` (WeatherForecastService), `BlazorMAS/Weather/WeatherForecast.cs` (WeatherForecast), `BlazorMAS/Services/IWeatherApi.cs` (IWeatherApi), `BlazorMAS.Tests/Fakes/FakeWeatherApi.cs` (Fake — Aufrufzähler)
- S05: `BlazorMAS/Components/Pages/Weather.razor` (Lade-/Fehlerpfad)

## Skeleton (contracts only)
### `BlazorMAS/Services/WeatherCache.cs` (application)
```csharp
namespace BlazorMAS.Services;

public sealed class WeatherCache
{
    public static readonly TimeSpan TTL = TimeSpan.FromMinutes(10);

    public WeatherCache(Microsoft.Extensions.Caching.Memory.IMemoryCache cache, WeatherForecastService forecasts) { }

    public Task<BlazorMAS.Weather.WeatherForecast> GetOrLoadAsync(BlazorMAS.Weather.Location location, CancellationToken cancellationToken)
        => throw new NotImplementedException(); // TODO: UC-03 Schritt 2–3, EC-02a; decisions 1–4
}
```

## Critical code
`BlazorMAS/Components/Pages/Weather.razor` — UC-03 Schritt 4: vollständiger Austausch, alter Ort weg:
```csharp
private async Task OnLocationSelectedAsync(BlazorMAS.Weather.Location location)
{
    _selected = location;
    await LoadAsync(location); // setzt _forecast erst nach Erfolg -> bei Fehler bleiben alte Daten stehen
}
```
