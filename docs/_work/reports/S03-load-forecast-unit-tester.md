# S03-load-forecast — unit-tester report
plan_id: 20261125-weather-forecast | slice: S03-load-forecast | date: 2026-11-25

✅ TESTS COMPLETE — S03-load-forecast

## Test matrix coverage
Test names from `docs/_work/requirements.md` (UC-02 test derivation) — all implemented unchanged:

| ID | Test Name | Status |
|----|-----------|--------|
| UC-02 Happy Path | `WeatherForecast_UC02_LoadWeatherForecast_WithValidLocation_ReturnsFiveDays` | ✅ |
| UC-02 MAPPING | `WeatherForecast_UC02_MapApiResponse_WithOpenMeteoPayload_ReturnsDailyWeatherValues` | ✅ |
| UC-02 MAPPING (optional fields) | `WeatherForecast_UC02_MapApiResponse_WithMissingUvAndCurrentValues_ReturnsNullUvAndCurrent` | ✅ |
| EC-02a API failure | `WeatherForecast_EC02a_WhenApiFails_ThrowsWeatherServiceException` | ✅ |
| EC-02a timeout | `WeatherForecast_EC02a_WhenApiTimesOut_ThrowsWeatherServiceException` | ✅ |
| EC-02a pass-through | `WeatherForecast_EC02a_WhenApiThrowsWeatherServiceException_RethrowsSameException` | ✅ |
| EC-02a missing/empty daily fields | `WeatherForecast_EC02a_WhenDailyFieldsAreMissing_ThrowsWeatherServiceException` (8 DataRows: absent `daily`, empty `time`/`weather_code`/`temperature_2m_max`/`temperature_2m_min`/`wind_speed_10m_max`/`wind_gusts_10m_max`, null entry in required array) | ✅ |
| EC-02a ragged arrays | `WeatherForecast_EC02a_WhenDailyArraysHaveDifferentLength_ThrowsWeatherServiceException` | ✅ |

## Deliverables
- `BlazorMAS.Tests/Services/WeatherForecastServiceTests.cs` (new) — 12 test methods / 15 test cases
- `BlazorMAS.Tests/Fakes/FakeWeatherApi.cs` (new) — hand-written fake behind `IWeatherApi`:
  prepared `OpenMeteoResponse` payload or prepared exception, records every call with its `Location`.
  No `HttpMessageHandler`, no mock framework (decision 1).

## Coverage notes
- UC-02 steps 2–3: five days mapped index-exactly from the parallel `daily` arrays
  (date, Min/Max, Wind/Böen, UV), `WeatherCondition` via WMO code (unknown code 999 and
  missing/null code → `WeatherCondition.Unknown`), `Location` passed through unchanged.
- Decision 4: `CurrentTemperatureC` set only on index 0 (today); all other days null;
  missing `current.temperature_2m` → null.
- Missing `uv_index_max` array → `UvIndexMax = null` on every day.
- EC-02a (decision 5): `HttpRequestException` and timeout are wrapped in
  `WeatherServiceException` with `InnerException` preserved; an already-mapped
  `WeatherServiceException` is rethrown unchanged (no double wrapping); no retry (1 call).

## Implementation fix during Step 5
`BlazorMAS/Services/WeatherForecastService.cs` — `FetchAsync` previously excluded every
`OperationCanceledException` from the mapping, so an HttpClient timeout
(`TaskCanceledException`, token NOT cancelled) escaped as the raw exception. Fixed: an
`OperationCanceledException` while the caller's token is NOT cancelled is now mapped to
`WeatherServiceException` (inner preserved); genuine UI cancellations still pass through.
Test expectation was correct per decision 5 ("Timeout → WeatherServiceException").

## Results
Command: `dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj --nologo -v q --logger "console;verbosity=minimal"`

```
Passed!  - Failed: 0, Passed: 66, Skipped: 0, Total: 66
```

(51 pre-existing tests from S01/S02 + 15 new S03 cases — all green, no skips.)

Ready for reviewer-blazor.
