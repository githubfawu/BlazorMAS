# S09-change-location-implementer-ui.md

✅ LAYER COMPLETE — S09-change-location / ui

## Files changed:
- `BlazorMAS/Components/Pages/Weather.razor`

## Migration needed:
- No

## Build check:
- ✅ 0 errors after 2 builds

## Assumptions:
- None

## Issues:
- None

## Blockers:
- None

## Next:
- Build-fixer (if needed)

## Changes Summary:
1. Removed the unused `@ref="locationSearch"` and its corresponding field from `Weather.razor`.
2. Removed the stray extra `}` at the very end of the file.
3. Implemented the latest-selection-wins pattern using `CancellationTokenSource`:
   - Added `_loadCts` field to track the current cancellation token source.
   - Modified `HandleLocationSelected` to cancel and dispose of the previous CTS before creating a new one.
   - Added checks to ignore stale results and errors (EC-03a).
4. Implemented error handling to keep previous data visible when loading a new location fails (EC-03b).
5. Added `Dispose()` method to properly clean up the CTS when the component is disposed.
6. Ensured that the `selectedLocation` and `_weatherForecast` are only updated together on success.

## Test Coverage:
The changes ensure that:
- When a new location is selected while a previous request is running, only the latest selection's result is shown (EC-03a).
- On error for a new location, the previously shown forecast and location stay visible together with the error message (EC-03b).
