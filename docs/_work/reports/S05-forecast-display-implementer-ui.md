✅ LAYER COMPLETE — S05-forecast-display / ui
Files created: BlazorMAS/Components/Weather/ForecastDayCard.razor
Files changed: BlazorMAS/Components/Pages/Weather.razor, BlazorMAS/Components/_Imports.razor
Migration needed: no
Build check: ✅ 0 errors after 2 builds (second build only confirmed exit code 0; first build produced no errors)
Assumptions:
- EC-02a retry: "Erneut versuchen" is rendered only while an error is shown and a location was selected; it re-invokes LoadAsync with the stored _selected Location (decision 3).
- IsToday is computed per card as `day.Date == DateOnly.FromDateTime(DateTime.Now)` in Weather.razor; no clock-disposal needed (no timer).
- UV display: Math.Round to integer (allowed per orchestrator note 5); "k/A" when UvIndexMax is null; recommendation text rendered only when SunProtectionAdvice.Derive returns non-null.
- Symbol URL: SymbolPath() starting with "/" is used app-relative (local fallback), otherwise appended to WeatherIcons.BASE_URL (jsDelivr / Material Design Icons, decision B1). HTML onerror falls back to /img/weather-unknown.svg.
- Footer attribution: Open-Meteo (https://open-meteo.com/) + Material Design Icons / Templarian, CC-BY 4.0 (https://materialdesignicons.com/) — replaces outdated decision 5 (open-meteo/icons).
- No Weather.razor.css created — Bootstrap card/row/col classes were sufficient (decision 6, optional).
Blockers: none
Next: build-fixer
