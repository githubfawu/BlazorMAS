# S04-forecast-values — UC-02 ViewForecast (value objects)
plan_id: 20261107-weather-forecast | wave: 3 | review batch: R2 | depends on: S03-sunscreen-recommendation | security-sensitive: no
context: UC-02 | - | Temperature, CloudCover, CloudCoverLevel, WindSpeed | tests: UC-02 (cloud)
skeleton: 720 chars | critical: 0 chars | TODOs: 3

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

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Temperature | Temperature in degrees Celsius | Value Object |
| CloudCover | Cloud cover in percent (0–100) mapped to a CloudCoverLevel | Value Object |
| CloudCoverLevel | Clear (0–20 %), Fair (21–50 %), Cloudy (51–80 %), Overcast (81–100 %); each has an icon and a German label | Value Object (enum) |
| WindSpeed | Wind speed in km/h; used for daily wind peak and gust peak | Value Object |

### Tests
- `CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel`
<!-- context:end -->

## Scope
UC-02 part 1 of 4: value objects only. Icon and German label of `CloudCoverLevel` are UI concerns (S07).

## Decisions
1. `CloudCover.Percent` is `int`; outside 0–100 → `ArgumentOutOfRangeException`. Infrastructure rounds provider decimals (S06).
2. `Level`: 0–20 Clear, 21–50 Fair, 51–80 Cloudy, 81–100 Overcast.
3. `WindSpeed` negative or `NaN` → `ArgumentOutOfRangeException`.
4. `Temperature` has no range check (complete record).
5. Test: `[DataRow]` per class boundary (0, 20, 21, 50, 51, 80, 81, 100).

## Files per Layer
- domain: `BlazorMAS.Domain/WeatherForecasts/Temperature.cs` (new), `BlazorMAS.Domain/WeatherForecasts/WindSpeed.cs` (new), `BlazorMAS.Domain/WeatherForecasts/CloudCover.cs` (new), `BlazorMAS.Domain/WeatherForecasts/CloudCoverLevel.cs` (new)
- application: none
- infrastructure: none | migration: none
- ui: none (S07)
- tests: `BlazorMAS.Domain.Tests/WeatherForecasts/CloudCoverTests.cs` (new)

## Reference
- domain: `BlazorMAS.Domain/WeatherForecasts/UvIndex.cs` | application: none | infrastructure: none | ui: none | tests: `BlazorMAS.Domain.Tests/WeatherForecasts/SunscreenRecommendationTests.cs`

## Uses
- S03: `BlazorMAS.Domain.Tests/BlazorMAS.Domain.Tests.csproj` (test project)

## Skeleton (contracts only)
### `BlazorMAS.Domain/WeatherForecasts/*.cs` (domain)
```csharp
namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record Temperature(double Celsius);

public sealed record WindSpeed
{
    public double KilometersPerHour { get; }
    public WindSpeed(double kilometersPerHour) => throw new NotImplementedException(); // TODO: decision 3
}

public enum CloudCoverLevel { Clear, Fair, Cloudy, Overcast }

public sealed record CloudCover
{
    public int Percent { get; }
    public CloudCoverLevel Level => throw new NotImplementedException(); // TODO: UC-02; decision 2
    public CloudCover(int percent) => throw new NotImplementedException(); // TODO: decision 1
}
```

## Critical code
none
