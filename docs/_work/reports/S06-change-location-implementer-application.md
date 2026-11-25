✅ LAYER COMPLETE — S06-change-location / application
Files created: BlazorMAS/Services/WeatherCache.cs
Files changed: none
Migration needed: no
Build check: ✅ 0 errors after 1 builds (2 nullable-Warnungen CS8600/CS8603 in WeatherCache.cs Zeile 47/49 — an build-fixer übergeben)
Assumptions: none
Blockers: none
Next: infrastructure (Program.cs: AddMemoryCache + AddScoped<WeatherCache>)

## Kernlogik
- `WeatherCache` gemäß Skeleton: `public static readonly TimeSpan TTL = TimeSpan.FromMinutes(10)`, ctor mit `private readonly`-Feldern `_cache` (IMemoryCache) und `_forecasts` (WeatherForecastService), jeweils mit `ArgumentNullException.ThrowIfNull`.
- `GetOrLoadAsync(Location, ct)`:
  1. `ArgumentNullException.ThrowIfNull(location)`.
  2. `_cache.TryGetValue(location, out WeatherForecast cached)` — Location-Record als Cache-Key (Value Equality, Entscheidung 2); Treffer → gecachter `WeatherForecast`.
  3. Sonst `_forecasts.LoadForecastAsync(location, ct)`; `WeatherServiceException` wird nie gecacht und unverändert durchgereicht (EC-02a, Entscheidung 3) — kein Force-Refresh-Parameter.
  4. Nur Erfolg wird mit `AbsoluteExpirationRelativeToNow = TTL` in den Cache geschrieben und zurückgegeben.
- XML-Doku auf Deutsch mit Verweis auf UC-03 Schritte 2–3 und EC-02a; Muster wie `LocationSearchService`/`WeatherForecastService` (sealed class, expliziter Ctor, nameof-fähige Exceptions).
- Keine anderen Dateien geändert; `Program.cs` (AddMemoryCache + AddScoped) bleibt infrastructure.
