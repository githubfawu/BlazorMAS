# S09-change-location — implementer report (ui)

✅ LAYER COMPLETE — S09-change-location / ui

## Files changed
- `BlazorMAS/Components/Pages/Weather.razor`

## Changes
- Added `@implements IDisposable`; new `Dispose()` cancels and disposes `_loadCts` (decision 1).
- Rewrote `LoadWeatherForecastAsync` per critical code:
  - Cancels and disposes the previous `_loadCts` before creating a new one (latest selection wins, EC-03a).
  - Passes the CTS token to `IWeatherForecastService.ViewForecastAsync(location, token)`.
  - Stale results and stale errors are discarded via CTS identity check (`cts != _loadCts`).
  - `_selectedLocation` is set together with `_weatherForecast` on success only (decision 3), so heading and data stay consistent.
  - On `WeatherProviderUnavailableException` the previous forecast stays visible and the S08 error message is shown above it (EC-03b, decision 4).
  - `_loading` is cleared only when the current CTS is still active, so a superseded load cannot hide the spinner of the newer load.
- Renamed `_error` → `_errorMessage` to match the critical code; markup updated accordingly.

## Checklist
- [x] CTS cancelled and disposed before replacement; `Dispose` never reads `.Token` of a disposed CTS
- [x] Stale response ignored (CTS identity check before applying result or error)
- [x] Error state and result state independent (error alert shown while previous cards stay visible)
- [x] `@code` methods small (cyclomatic complexity ≤ 5); `ERROR_MESSAGE` const reused, no new magic strings
- [x] Build: `dotnet build BlazorMAS.slnx` → 0 warnings, 0 errors

## Assumptions
- none

## Blockers
- none
