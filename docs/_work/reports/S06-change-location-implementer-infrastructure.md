# S06-change-location — implementer / infrastructure

plan_id: 20261125-weather-forecast | slice: S06-change-location | layer: infrastructure | date: 2026-11-25

```
✅ LAYER COMPLETE — S06-change-location / infrastructure
Files created: none
Files changed: BlazorMAS/Program.cs
Migration needed: no
Build check: ✅ 0 errors after 2 builds (BlazorMAS/BlazorMAS.csproj, exit code 0)
Assumptions: none
Blockers: none
Next: ui
```

## What was done

`BlazorMAS/Program.cs` — Decision 5 (DI): added the in-memory cache registration directly below the
existing weather registrations from S02/S03, following the same comment style
(`// Weather feature (S06, decision 5): ...`):

- `builder.Services.AddMemoryCache();`
- `builder.Services.AddScoped<WeatherCache>();`

No `using` import was needed: `AddMemoryCache()` is an `IServiceCollection` extension in
`Microsoft.Extensions.DependencyInjection`, which is covered by the Web SDK implicit usings; `WeatherCache`
is already reachable through the existing `using BlazorMAS.Services;`.

## Notes for the next layer

- `WeatherCache` (application layer, `BlazorMAS/Services/WeatherCache.cs`) exists with the contracted
  signature `GetOrLoadAsync(Location, CancellationToken)` and the public `TTL` constant — the UI can inject
  `WeatherCache` instead of `WeatherForecastService`.
- Two nullable warnings are reported in `BlazorMAS/Services/WeatherCache.cs` (CS8600 line 47, CS8603 line 49,
  from `_cache.TryGetValue(location, out WeatherForecast cached)`). They are in an application-layer file, so
  they were left untouched for `build-fixer`.

## Project references

`BlazorMAS/BlazorMAS.csproj` unchanged — no new package or project reference required
(`Microsoft.Extensions.Caching.Memory` ships with the ASP.NET Core shared framework).
