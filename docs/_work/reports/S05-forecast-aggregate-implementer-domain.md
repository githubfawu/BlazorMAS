# S05-forecast-aggregate — implementer report (domain)

✅ LAYER COMPLETE — S05-forecast-aggregate / domain

## Files created
- `BlazorMAS.Domain/WeatherForecasts/CurrentConditions.cs`
- `BlazorMAS.Domain/WeatherForecasts/DailyForecast.cs`
- `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs`

## Files changed
- none

## Migration needed
no

## Build check
✅ 0 errors after 1 build (`dotnet build BlazorMAS.Domain/BlazorMAS.Domain.csproj -nologo -v q`)

## Implementation notes
- `CurrentConditions`: immutable positional record wrapping `Temperature` (skeleton contract).
- `DailyForecast` (entity, identity = `Date`):
  - Decision 1: null `minTemperature`/`maxTemperature`/`cloudCover`/`windPeak`/`gustPeak` → `ArgumentNullException` (via `ArgumentNullException.ThrowIfNull`); `MinTemperature.Celsius > MaxTemperature.Celsius` → `ArgumentException`. `uvIndex` may be `null`.
  - EC-02b / decision 3: `SunscreenRecommendation` property delegates to `SunscreenRecommendation.For(UvIndex)` → `null` when `UvIndex` is `null` (the "keine Angabe" text is rendered in S08).
- `WeatherForecast` (aggregate root):
  - Decision 2: null `location`/`currentConditions`/`dailyForecasts` → `ArgumentNullException`; count != `DAY_COUNT` (5) → `ArgumentException`; dates not consecutive ascending calendar days → `ArgumentException`. Stores a read-only copy (`ToArray()`).
  - Decision 4: no time zone logic in the domain.
- Skeleton contract kept exactly (namespaces, names, public signatures, `DAY_COUNT` constant).
- No framework references; pure C# + `System.*` only.

## Assumptions
- none

## Blockers
- none

## Next
application (none for this slice — S06)
