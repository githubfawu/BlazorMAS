# S05-forecast-aggregate — UC-02 ViewForecast (aggregate)
plan_id: 20261107-weather-forecast | wave: 4 | review batch: R2 | depends on: S01-search-location, S03-sunscreen-recommendation, S04-forecast-values | security-sensitive: no
context: UC-02 | EC-02b | WeatherForecast, CurrentConditions, DailyForecast, UvIndex, SunscreenRecommendation | tests: UC-02 (wind), EC-02b
skeleton: 1 290 chars | critical: 0 chars | TODOs: 3

<!-- context:begin -->
### Use case
### UC-02: ViewForecast
- **Actor:** Anonymous User
- **Precondition:** User has selected a Location (UC-01)
- **Steps:**
  1. System loads the WeatherForecast for the Location (server-side cache, about 10 minutes per Location)
  2. System shows for today: current temperature in °C plus min/max, cloud cover icon with label, wind peak and gust peak in km/h, UV index with sunscreen recommendation
  3. System shows the next 4 days in the same form, except that no current temperature is shown (min/max only)
- **Success:** 5 day cards (today + 4) are visible with all values; days are calendar days in the Location's time zone

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-02b | UC-02 | UV index missing in provider response | Day shows "keine Angabe" and no sunscreen recommendation |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| WeatherForecast | Weather data of one Location: current conditions plus 5 daily forecasts (today + next 4 days) | Aggregate Root |
| CurrentConditions | Current temperature in °C of the selected Location | Value Object |
| DailyForecast | Forecast for one calendar day: min/max temperature, cloud cover, wind peak, gust peak, UV index | Entity |
| UvIndex | Daily maximum UV index (non-negative number); may be unknown | Value Object |
| SunscreenRecommendation | German advice text (incl. sun protection factor hint) derived from a UvRiskLevel | Value Object |

### Tests
- `DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh`
- `DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation`
<!-- context:end -->

## Scope
UC-02 part 2 of 4: aggregate + entity. EC-02b here = `SunscreenRecommendation` is `null` when `UvIndex` is `null`; the text "keine Angabe" is rendered in S08.

## Decisions
1. `DailyForecast` (entity, identity = `Date`): `MinTemperature.Celsius > MaxTemperature.Celsius` → `ArgumentException`; null arguments (except `uvIndex`) → `ArgumentNullException`.
2. `WeatherForecast` (aggregate root): exactly `DAY_COUNT` daily forecasts, consecutive ascending dates → else `ArgumentException`; stores a read-only copy of the list.
3. `SunscreenRecommendation` property delegates to `SunscreenRecommendation.For(UvIndex)` (S03).
4. Domain stays free of time zone logic — dates come from the provider in the Location's time zone (S06).

## Files per Layer
- domain: `BlazorMAS.Domain/WeatherForecasts/CurrentConditions.cs` (new), `BlazorMAS.Domain/WeatherForecasts/DailyForecast.cs` (new), `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs` (new)
- application: none (S06)
- infrastructure: none | migration: none
- ui: none (S08)
- tests: `BlazorMAS.Domain.Tests/WeatherForecasts/DailyForecastTests.cs` (new)

## Reference
- domain: `BlazorMAS.Domain/WeatherForecasts/CloudCover.cs` | application: none | infrastructure: none | ui: none | tests: `BlazorMAS.Domain.Tests/WeatherForecasts/CloudCoverTests.cs`

## Uses
- S01: `BlazorMAS.Domain/Locations/Location.cs` (Location)
- S03: `BlazorMAS.Domain/WeatherForecasts/UvIndex.cs` (UvIndex), `BlazorMAS.Domain/WeatherForecasts/SunscreenRecommendation.cs` (SunscreenRecommendation)
- S04: `BlazorMAS.Domain/WeatherForecasts/Temperature.cs` (Temperature), `BlazorMAS.Domain/WeatherForecasts/WindSpeed.cs` (WindSpeed), `BlazorMAS.Domain/WeatherForecasts/CloudCover.cs` (CloudCover)

## Skeleton (contracts only)
### `BlazorMAS.Domain/WeatherForecasts/*.cs` (domain)
```csharp
namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record CurrentConditions(Temperature Temperature);

public sealed class DailyForecast
{
    public DateOnly Date { get; }
    public Temperature MinTemperature { get; }
    public Temperature MaxTemperature { get; }
    public CloudCover CloudCover { get; }
    public WindSpeed WindPeak { get; }
    public WindSpeed GustPeak { get; }
    public UvIndex? UvIndex { get; }
    public SunscreenRecommendation? SunscreenRecommendation => throw new NotImplementedException(); // TODO: EC-02b; decision 3
    public DailyForecast(DateOnly date, Temperature minTemperature, Temperature maxTemperature,
        CloudCover cloudCover, WindSpeed windPeak, WindSpeed gustPeak, UvIndex? uvIndex)
        => throw new NotImplementedException(); // TODO: UC-02; decision 1
}

public sealed class WeatherForecast
{
    public const int DAY_COUNT = 5;
    public Location Location { get; }
    public CurrentConditions CurrentConditions { get; }
    public IReadOnlyList<DailyForecast> DailyForecasts { get; }
    public WeatherForecast(Location location, CurrentConditions currentConditions, IReadOnlyList<DailyForecast> dailyForecasts)
        => throw new NotImplementedException(); // TODO: UC-02; decision 2
}
```

## Critical code
none
