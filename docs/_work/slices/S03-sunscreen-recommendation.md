# S03-sunscreen-recommendation — UC-04 ShowSunscreenRecommendation (domain)
plan_id: 20261107-weather-forecast | wave: 2 | review batch: R2 | depends on: S00-setup | security-sensitive: no
context: UC-04 | EC-04a, EC-04b, EC-04c | UvIndex, UvRiskLevel, SunscreenRecommendation | tests: UC-04, EC-04a, EC-04b, EC-04c
skeleton: 700 chars | critical: 0 chars | TODOs: 3

<!-- context:begin -->
### Use case
### UC-04: ShowSunscreenRecommendation
- **Actor:** Anonymous User
- **Precondition:** A DailyForecast with a UvIndex is displayed
- **Steps:**
  1. System maps the daily UvIndex to a UvRiskLevel (WHO scale)
  2. System shows the UV index and the SunscreenRecommendation for that day
- **Success:** Each day shows UV index and a matching German recommendation:
  - Low (0–2): no sunscreen needed
  - Moderate (3–5): sunscreen SPF 15–30 recommended
  - High (6–7): SPF 30–50, seek shade around midday
  - VeryHigh (8–10): SPF 50+, avoid midday sun, cover up
  - Extreme (11+): SPF 50+, avoid staying outdoors, full protection

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-04a | UC-04 | UV index exactly at 2/3, 5/6, 7/8, 10/11 | Upper-class boundary belongs to the higher level (3 = Moderate, 6 = High, 8 = VeryHigh, 11 = Extreme) |
| EC-04b | UC-04 | UV index unknown | No recommendation |
| EC-04c | UC-04 | UV index negative | Throw ArgumentOutOfRangeException |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| UvIndex | Daily maximum UV index (non-negative number); may be unknown | Value Object |
| UvRiskLevel | WHO category of a UvIndex: Low (0–2), Moderate (3–5), High (6–7), VeryHigh (8–10), Extreme (11+) | Value Object (enum) |
| SunscreenRecommendation | German advice text (incl. sun protection factor hint) derived from a UvRiskLevel | Value Object |

### Tests
- `SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel`
- `UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel`
- `SunscreenRecommendation_EC04b_WhenUvIndexUnknown_ReturnsNoRecommendation`
- `UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException`
<!-- context:end -->

## Scope
UC-04 domain + tests. Display of UV index and recommendation happens in `DailyForecastCard` (S07).

## Decisions
1. Provider values are decimals (e.g. 2.6): `RiskLevel` classifies `Math.Round(Value, MidpointRounding.AwayFromZero)` — 0–2 Low, 3–5 Moderate, 6–7 High, 8–10 VeryHigh, ≥ 11 Extreme.
2. `UvIndex` ctor: negative, `NaN` or infinity → `ArgumentOutOfRangeException` (EC-04c).
3. Unknown UV index = `null` `UvIndex`; `SunscreenRecommendation.For(null)` → `null` (EC-04b).
4. German texts (exact): Low "Kein Sonnenschutz erforderlich." · Moderate "Sonnenschutz mit LSF 15–30 empfohlen." · High "LSF 30–50 verwenden, mittags Schatten suchen." · VeryHigh "LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken." · Extreme "LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz."
5. EC-04a test: `[DataRow]` per boundary pair (2/3, 5/6, 7/8, 10/11).

## Files per Layer
- domain: `BlazorMAS.Domain/WeatherForecasts/UvIndex.cs` (new), `BlazorMAS.Domain/WeatherForecasts/UvRiskLevel.cs` (new), `BlazorMAS.Domain/WeatherForecasts/SunscreenRecommendation.cs` (new)
- application: none
- infrastructure: none | migration: none
- ui: none (S07)
- tests: `BlazorMAS.Domain.Tests/BlazorMAS.Domain.Tests.csproj` (new — MSTest.Sdk, refs Domain), `BlazorMAS.Domain.Tests/WeatherForecasts/SunscreenRecommendationTests.cs` (new — all 4 tests), `BlazorMAS.slnx` (change: add test project)

## Reference
- domain: `BlazorMAS.Domain/Locations/LocationQuery.cs` (if S01 is done, else none) | application: none | infrastructure: none | ui: none

## Uses
- S00: `BlazorMAS.Domain/BlazorMAS.Domain.csproj`

## Skeleton (contracts only)
### `BlazorMAS.Domain/WeatherForecasts/*.cs` (domain)
```csharp
namespace BlazorMAS.Domain.WeatherForecasts;

public enum UvRiskLevel { Low, Moderate, High, VeryHigh, Extreme }

public sealed record UvIndex
{
    public double Value { get; }
    public UvRiskLevel RiskLevel => throw new NotImplementedException(); // TODO: UC-04, EC-04a; decision 1
    public UvIndex(double value) => throw new NotImplementedException(); // TODO: EC-04c; decision 2
}

public sealed record SunscreenRecommendation
{
    public string Text { get; }
    private SunscreenRecommendation(string text) => Text = text;
    public static SunscreenRecommendation? For(UvIndex? uvIndex) => throw new NotImplementedException(); // TODO: UC-04, EC-04b; decisions 3-4
}
```

## Critical code
none
