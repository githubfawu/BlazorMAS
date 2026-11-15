# Unit Tester Report — S09-change-location (mode=run)

**Date:** 2026-11-15
**Plan:** 20261107-weather-forecast
**Scope:** `BlazorMAS.Tests` (bUnit component tests, `Components/Pages/WeatherPageTests.cs`)

## Issue

3 failing bUnit tests with `ComponentNotFoundException: A component of type Weather was not found in the render tree`.

**Root cause:** `Render<Weather>(_ => { })` resolved to the `Render<TComponent>(RenderFragment)` overload, which renders the (empty) fragment instead of the `Weather` component — so no `Weather` instance existed in the render tree.

## Fix (test code only)

Replaced the `RenderFragment` overload with the parameterless generic overload in all three tests:

```csharp
var cut = Render<Weather>();
```

- `WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation`
- `WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse`
- `WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData`

No source code changes.

## Results

```
dotnet test --project BlazorMAS.Tests/BlazorMAS.Tests.csproj -v q
```

| Total | Passed | Failed | Skipped |
|-------|--------|--------|---------|
| 3     | 3      | 0      | 0       |

✅ All tests green. Ready for reviewer-blazor.
