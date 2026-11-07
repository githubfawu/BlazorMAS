# S09-change-location — UC-03 ChangeLocation
plan_id: 20261107-weather-forecast | wave: 7 | review batch: R4 | depends on: S08-view-forecast-ui | security-sensitive: no
context: UC-03 | EC-03a, EC-03b | Location, WeatherForecast, WeatherProviderUnavailableException | tests: UC-03, EC-03a, EC-03b
skeleton: 230 chars | critical: 790 chars | TODOs: 1

<!-- context:begin -->
### Use case
### UC-03: ChangeLocation
- **Actor:** Anonymous User
- **Precondition:** A WeatherForecast is displayed
- **Steps:**
  1. User searches and selects a different Location
  2. System loads the WeatherForecast for the new Location and replaces the displayed data
- **Success:** Page shows only data of the newly selected Location

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-03a | UC-03 | Location changed again before previous load finished | Stale response discarded, latest selection wins |
| EC-03b | UC-03 | Loading new Location fails | Error shown, previously displayed data stays |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Location | Selectable place (name, region, country, latitude, longitude, time zone) found by place name or postal code | Value Object |
| WeatherForecast | Weather data of one Location: current conditions plus 5 daily forecasts (today + next 4 days) | Aggregate Root |
| WeatherProviderUnavailableException | Raised when the external provider cannot be reached, times out or returns an error | Domain Exception |

### Tests
- `WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation`
- `WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse`
- `WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData`
<!-- context:end -->

## Decisions
1. `Weather.razor` gets `@implements IDisposable`; `Dispose()` cancels and disposes `_loadCts`.
2. `LoadWeatherForecastAsync` (from S08) is rewritten per critical code: latest selection wins via CTS identity; stale results and stale errors are ignored.
3. The heading Location (`_selectedLocation`) is set **together with** `_weatherForecast` on success only, so on EC-03b heading and data stay consistent (previous Location).
4. EC-03b: error text from S08 decision 1 is shown above the still visible previous cards.
5. Test project `BlazorMAS.Tests`: MSTest.Sdk + `bunit` (2.x), refs `BlazorMAS`; test class derives from `Bunit.BunitContext` (see unit-testing skill).
6. Tests use hand-written `FakeWeatherForecastService` (one `TaskCompletionSource<WeatherForecast>` per Location) and `FakeLocationSearchService`; selection is triggered via `cut.FindComponent<LocationSearch>().Instance.OnLocationSelected` inside `cut.InvokeAsync`. For EC-03a start both selections first, complete the newer one, then the older one.

## Files per Layer
- domain: none
- application: none
- infrastructure: none | migration: none
- ui: `BlazorMAS/Components/Pages/Weather.razor` (change: cancellation + latest-wins + keep previous data)
- tests: `BlazorMAS.Tests/BlazorMAS.Tests.csproj` (new), `BlazorMAS.Tests/Components/Pages/WeatherPageTests.cs` (new), `BlazorMAS.slnx` (change: add test project)

## Reference
- domain: none | application: none | infrastructure: none | ui: `BlazorMAS/Components/Weather/LocationSearch.razor` (CTS pattern) | tests: `BlazorMAS.Application.Tests/Locations/LocationSearchServiceTests.cs` (fake pattern)

## Uses
- S01: `BlazorMAS.Domain/Locations/Location.cs` (Location), `BlazorMAS.Application/Locations/ILocationSearchService.cs` (ILocationSearchService)
- S02: `BlazorMAS/Components/Weather/LocationSearch.razor` (LocationSearch, OnLocationSelected), `BlazorMAS.Domain/Exceptions/WeatherProviderUnavailableException.cs` (WeatherProviderUnavailableException)
- S05: `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs` (WeatherForecast)
- S06: `BlazorMAS.Application/WeatherForecasts/IWeatherForecastService.cs` (IWeatherForecastService)
- S08: `BlazorMAS/Components/Pages/Weather.razor` (LoadWeatherForecastAsync), `BlazorMAS/Components/Weather/DailyForecastCard.razor` (DailyForecastCard)

## Skeleton (contracts only)
### `BlazorMAS/Components/Pages/Weather.razor` (ui, `@code` additions)
```csharp
private CancellationTokenSource? _loadCts;
public void Dispose() => throw new NotImplementedException(); // TODO: UC-03; decision 1
```

## Critical code
### `Weather.razor` — `LoadWeatherForecastAsync`
```csharp
_loadCts?.Cancel();
_loadCts?.Dispose();
var cts = _loadCts = new CancellationTokenSource();
var token = cts.Token;
_errorMessage = null;
try
{
    var forecast = await WeatherForecastService.ViewForecastAsync(location, token);
    if (cts != _loadCts) return; // EC-03a: superseded
    _weatherForecast = forecast;
    _selectedLocation = location;
}
catch (OperationCanceledException) when (token.IsCancellationRequested) { }
catch (WeatherProviderUnavailableException ex)
{
    if (cts != _loadCts) return; // EC-03a: stale error
    Logger.LogWarning(ex, "Loading the weather forecast failed.");
    _errorMessage = ERROR_MESSAGE; // EC-03b: _weatherForecast stays
}
```
