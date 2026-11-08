✅ LAYER COMPLETE — S08-view-forecast-ui / ui
Files created: BlazorMAS/Components/Weather/DailyForecastCard.razor
Files changed: BlazorMAS/Components/Pages/Weather.razor, BlazorMAS/Components/App.razor, BlazorMAS/Components/_Imports.razor
Migration needed: no
Build check: ✅ 0 errors after 1 builds
Assumptions:
- Card header: DailyForecastCard has no index parameter (skeleton contract), so "Heute" is shown when CurrentConditions is set (only index 0 receives it); otherwise weekday + date.
- Loading state hides previous cards while loading; previous data is cleared on each selection (superseded loads / keep-previous are S09).
Issues: n/a
Blockers: wwwroot/lib/bootstrap-icons/ is missing (no bootstrap-icons.min.css, no fonts). Icons will not render until the human copies the files (decision 7); the stylesheet link in App.razor is already added and will 404 until then.
Next: build-fixer
