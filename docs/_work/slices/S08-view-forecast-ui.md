# S08-view-forecast-ui — UC-02 ViewForecast (forecast page + day cards)
plan_id: 20261107-weather-forecast | wave: 6 | review batch: R4 | depends on: S02-search-location-ui, S06-forecast-provider | security-sensitive: no
context: UC-02 | EC-02a, EC-02b | DailyForecast, CurrentConditions, CloudCoverLevel, UvIndex, SunscreenRecommendation, WeatherProviderUnavailableException | tests: -
skeleton: 470 chars | critical: 380 chars | TODOs: 2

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
| EC-02a | UC-02 | Provider unreachable / timeout / error | Throw WeatherProviderUnavailableException; UI shows understandable German error |
| EC-02b | UC-02 | UV index missing in provider response | Day shows "keine Angabe" and no sunscreen recommendation |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| DailyForecast | Forecast for one calendar day: min/max temperature, cloud cover, wind peak, gust peak, UV index | Entity |
| CurrentConditions | Current temperature in °C of the selected Location | Value Object |
| CloudCoverLevel | Clear (0–20 %), Fair (21–50 %), Cloudy (51–80 %), Overcast (81–100 %); each has an icon and a German label | Value Object (enum) |
| UvIndex | Daily maximum UV index (non-negative number); may be unknown | Value Object |
| SunscreenRecommendation | German advice text (incl. sun protection factor hint) derived from a UvRiskLevel | Value Object |
| WeatherProviderUnavailableException | Raised when the external provider cannot be reached, times out or returns an error | Domain Exception |

### Tests
_none — UC-02/EC-02 tests are in S04–S07; UI behaviour tests follow in S09._
<!-- context:end -->

## Scope
UC-02 UI; also renders the UC-04 output (UV index + SunscreenRecommendation per day, domain from S03). Superseded loads and "keep previous data" are S09.

## Decisions
1. `Weather.razor`: on selection set `_selectedLocation`, show "Wetterdaten werden geladen …", call `ViewForecastAsync`; catch `WeatherProviderUnavailableException` → `private const string ERROR_MESSAGE = "Die Wetterdaten sind derzeit nicht verfügbar. Bitte versuchen Sie es später erneut."` (EC-02a); log warning via injected `ILogger<Weather> Logger`.
2. Heading shows the selected Location from page state as `Name, Region, Country` (Region omitted if empty).
3. Cards: Bootstrap `card` in `row row-cols-1 row-cols-md-5 g-3`; header "Heute" for index 0, else German weekday + date (`CultureInfo.GetCultureInfo("de-DE")`, `"dddd, dd.MM."`).
4. Values (de-DE, 0 decimals): current "Aktuell {x} °C" only when `CurrentConditions` is set; "Min {x} °C / Max {y} °C"; "Wind bis {x} km/h", "Böen bis {y} km/h".
5. `CloudCoverLevel` → icon + label (private switch in the card): Clear `bi-sun` "Klar", Fair `bi-cloud-sun` "Heiter", Cloudy `bi-cloud` "Bewölkt", Overcast `bi-clouds` "Bedeckt".
6. UV: "UV-Index {x}" + `SunscreenRecommendation.Text`; `UvIndex` null → "UV-Index: keine Angabe", no recommendation (EC-02b).
7. `App.razor`: add `<link rel="stylesheet" href="@Assets["lib/bootstrap-icons/bootstrap-icons.min.css"]" />` after bootstrap. **Blocker:** `wwwroot/lib/bootstrap-icons/` holds only an empty `fonts/` folder — the human must copy `bootstrap-icons.min.css` (folder root) and `fonts/bootstrap-icons.woff2/.woff` from the official Bootstrap Icons release before this slice.

## Files per Layer
- domain: none
- application: none
- infrastructure: none | migration: none
- ui: `BlazorMAS/Components/Weather/DailyForecastCard.razor` (new), `BlazorMAS/Components/Pages/Weather.razor` (change: load + render forecast), `BlazorMAS/Components/App.razor` (change: icons stylesheet), `BlazorMAS/Components/_Imports.razor` (change: `@using BlazorMAS.Domain.WeatherForecasts`, `BlazorMAS.Application.WeatherForecasts`, `BlazorMAS.Domain.Exceptions`)
- tests: none

## Reference
- domain: none | application: none | infrastructure: none | ui: `BlazorMAS/Components/Weather/LocationSearch.razor`

## Uses
- S01: `BlazorMAS.Domain/Locations/Location.cs` (Location)
- S02: `BlazorMAS/Components/Weather/LocationSearch.razor` (LocationSearch, OnLocationSelected), `BlazorMAS/Components/Pages/Weather.razor`, `BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` (WeatherProviderUnavailableException)
- S03: `BlazorMAS.Domain/WeatherForecasts/UvIndex.cs` (UvIndex), `.../SunscreenRecommendation.cs` (SunscreenRecommendation)
- S04: `BlazorMAS.Domain/WeatherForecasts/CloudCover.cs` (CloudCover), `.../CloudCoverLevel.cs` (CloudCoverLevel), `.../Temperature.cs`, `.../WindSpeed.cs`
- S05: `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs` (WeatherForecast), `.../DailyForecast.cs` (DailyForecast), `.../CurrentConditions.cs` (CurrentConditions)
- S06: `BlazorMAS.Application/WeatherForecasts/IWeatherForecastService.cs` (IWeatherForecastService)

## Skeleton (contracts only)
### `BlazorMAS/Components/Weather/DailyForecastCard.razor` (ui)
```razor
@code {
    [Parameter, EditorRequired] public DailyForecast DailyForecast { get; set; } = default!;
    [Parameter] public CurrentConditions? CurrentConditions { get; set; }
    // TODO: UC-02, EC-02b, UC-04; decisions 3-6
}
```

### `BlazorMAS/Components/Pages/Weather.razor` (ui, `@code` additions)
```csharp
[Inject] private IWeatherForecastService WeatherForecastService { get; set; } = default!;
private async Task LoadWeatherForecastAsync(Location location)
    => throw new NotImplementedException(); // TODO: UC-02, EC-02a; decisions 1-2
```

## Critical code
### `Weather.razor` — parameter wiring
```razor
<LocationSearch OnLocationSelected="LoadWeatherForecastAsync" />

@for (var i = 0; i < _weatherForecast.DailyForecasts.Count; i++)
{
    var dailyForecast = _weatherForecast.DailyForecasts[i];
    <DailyForecastCard @key="dailyForecast.Date" DailyForecast="dailyForecast"
                       CurrentConditions="@(i == 0 ? _weatherForecast.CurrentConditions : null)" />
}
```
