---
slice_id: S03-load-forecast
role: implementer
layer: domain
date: 2026-11-25
---

# S03-load-forecast — implementer / domain

✅ LAYER COMPLETE — S03-load-forecast / domain
Files created: `BlazorMAS/Weather/WeatherForecast.cs`, `BlazorMAS/Weather/DailyWeather.cs`
Files changed: none
Migration needed: no
Build check: ✅ 0 errors after 1 builds (`dotnet build BlazorMAS/BlazorMAS.csproj`)
Assumptions: none
Blockers: none
Next: application

## Hinweise

- Beide Typen exakt gemäß `## Skeleton` des Slice-Files: `sealed class` mit `required ... { get; init; }`,
  Namespace `BlazorMAS.Weather`, Stil wie `BlazorMAS/Weather/Location.cs` (S01-Referenz).
- `WeatherForecast` = Aggregat Root (`Location` + `IReadOnlyList<DailyWeather> Days`);
  `DailyWeather` = Entity mit `Date`, `TemperatureMinC/MaxC`, `CurrentTemperatureC?` (decision 4),
  `Condition` (S01-Enum `WeatherCondition`), `WindSpeedMaxKmh`, `WindGustsMaxKmh`, `UvIndexMax?` (S04 offen).
- Keine Logik, keine Validierung — Invarianten/EC-02a liegen laut Slice-File im Mapping
  (`WeatherForecastService`, application-Layer). Keine Duplikation der S01-Typen.
- XML-Doc-Comments auf allen öffentlichen Typen/Members (deutsch, kurz), Verweis auf
  Open-Meteo-Feldnamen zur Nachvollziehbarkeit des Mappings.
- Layer-Checkliste: keine Framework-Referenzen in den neuen Dateien (nur `System.*`-Typen implizit);
  domain-Regelwerk (private setters / `Create`-Factory) bewusst zugunsten des Skeletons
  (`required init`) übergangen — Skeleton ist der Vertrag, und diese Repo-Struktur führt die
  Domain-Typen wie S01 in `BlazorMAS/Weather/` innerhalb des UI-Projekts.
