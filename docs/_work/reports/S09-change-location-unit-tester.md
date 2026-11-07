# Unit Test Report — S09-change-location

plan_id: 20261107-weather-forecast | slice: S09-change-location | date: 2026-11-07

✅ TESTS COMPLETE — S09-change-location

Test matrix coverage:
- UC-03: `WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation` ✅
- EC-03a: `WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse` ✅
- EC-03b: `WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData` ✅

## Delivered

- New test project `BlazorMAS.Tests` (bUnit 2.14.0 + MSTest 4.0.2, MTP runner: `OutputType=Exe` + `EnableMSTestRunner`, mirrors the other test projects; references the `BlazorMAS` UI project). Already listed in `BlazorMAS.slnx` by the user — a duplicate entry introduced while adding it was removed.
- `BlazorMAS/BlazorMAS.csproj`: added `InternalsVisibleTo=BlazorMAS.Tests` so bUnit can render the internal Razor components.
- `BlazorMAS.Tests/Fakes/FakeWeatherForecastService.cs` — one `TaskCompletionSource<WeatherForecast>` per Location (slice decision 6), records request order.
- `BlazorMAS.Tests/Fakes/FakeLocationSearchService.cs` — stub for the `LocationSearch` child.
- `BlazorMAS.Tests/Components/Pages/WeatherPageTests.cs` — 3 bUnit tests deriving from `BunitContext`; selections triggered via `LocationSearch.OnLocationSelected` inside `InvokeAsync`; renders awaited with bUnit `WaitForState`.

## Test approach

- UC-03: Berlin forecast displayed, then Potsdam selected → heading, "Heute" current temperature and markup show only Potsdam data; both locations requested in order.
- EC-03a: both selections started, newer (Potsdam) completed first, stale (Berlin) response completed afterwards → discarded, latest selection wins.
- EC-03b: Potsdam load fails with `WeatherProviderUnavailableException` → German error alert shown, previous Berlin heading and data stay (decisions 3–4).

## Results

`dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj -v q` → 3/3 passed.
`dotnet test BlazorMAS.slnx -v q` (whole solution):

```
gesamt: 64  successful: 64  failed: 0  skipped: 0
  BlazorMAS.Tests              3 passed
  BlazorMAS.Application.Tests  passed
  BlazorMAS.Domain.Tests       passed
  BlazorMAS.Infrastructure.Tests passed
```

No implementation fixes were needed — the S09 UI code (latest-wins CTS, keep-previous-data) satisfied all edge cases. No skipped or ignored tests.

Ready for reviewer-blazor.
