✅ LAYER COMPLETE — S09-change-location / ui
Files created: none
Files changed: BlazorMAS/Components/Pages/Weather.razor
Migration needed: no
Build check: ✅ 0 errors after 1 builds
Assumptions: none
Blockers: none
Next: build-fixer

## Notes

Changes to `BlazorMAS/Components/Pages/Weather.razor` only (domain/application/infrastructure: nothing to do per slice file):

- Added `@implements IDisposable` (decision 1); `Dispose()` cancels and disposes `_loadCts` and nulls the field — it never reads `.Token` of a disposed CTS.
- Rewrote `LoadWeatherForecastAsync` exactly per the `## Critical code` block (decision 2):
  - Cancels and disposes the previous `_loadCts` before creating a new one; captures `cts`/`token` locally.
  - Success path: `if (cts != _loadCts) return;` discards stale responses (EC-03a), then sets `_weatherForecast` and `_selectedLocation` together, on success only (decision 3).
  - `catch (OperationCanceledException) when (token.IsCancellationRequested)` swallows superseded loads (EC-03a).
  - `catch (WeatherProviderUnavailableException)`: stale errors from superseded loads are ignored (EC-03a); otherwise logs a warning and sets `_errorMessage = ERROR_MESSAGE` while `_weatherForecast` and `_selectedLocation` stay unchanged, so the previous heading and cards remain visible under the error alert (EC-03b, decision 4). The template already renders the error alert independently of the data block (S08), so no markup change was needed.
- `_loading` is cleared in `finally` only when `cts == _loadCts`, so a superseded load never clears the busy flag of the latest selection.
- No `TODO`/`NotImplementedException` left; no new `[Parameter]`s; no background-callback state changes.

Public API supports the listed test names: tests can trigger `LoadWeatherForecastAsync` via `LocationSearch.OnLocationSelected` and exercise EC-03a (two pending `TaskCompletionSource`s, complete newer then older) and EC-03b (fault the task with `WeatherProviderUnavailableException`, assert error text + previous data) against this component.

Test project `BlazorMAS.Tests` (`## Files per Layer` → tests) is out of scope for this ui-layer call and was not created.
