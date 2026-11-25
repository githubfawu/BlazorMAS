# S06-change-location — implementer ui

✅ LAYER COMPLETE — S06-change-location / ui
Files created: none
Files changed: BlazorMAS/Components/Pages/Weather.razor
Migration needed: no
Build check: ✅ 0 errors after 1 build
Assumptions: none
Blockers: none
Next: build-fixer

## Kernänderung
- `@inject WeatherForecastService ForecastService` → `@inject WeatherCache WeatherCache` (Decision 6).
- `LoadAsync` ruft jetzt `WeatherCache.GetOrLoadAsync(location, CancellationToken.None)` statt `WeatherForecastService.LoadForecastAsync` — Try/Catch, Loading-State, `InvokeAsync(StateHasChanged)` und der EC-02a-Fehlerpfad ("Erneut versuchen", alte Daten bleiben stehen) bleiben unverändert aus S05.
- Critical code aus dem Slice ergänzt: `OnLocationSelectedAsync(Location)` setzt `_selected = location` und ruft `LoadAsync(location)`; `LocationSearch.OnLocationSelected` ist auf diesen Handler umgestellt — `_forecast` wird erst nach erfolgreichem Load vollständig ausgetauscht (UC-03 Schritt 4, alter Ort danach weg).
- `Program.cs` (AddMemoryCache + AddScoped<WeatherCache>) war bereits aus der infrastructure-Schicht vorhanden — nicht geändert.
