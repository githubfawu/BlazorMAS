---
slice_id: S08-view-forecast-ui
role: implementer
layer: ui
date: 2026-11-07
---

# S08-view-forecast-ui — implementer (ui) report

✅ LAYER COMPLETE — S08-view-forecast-ui / ui
Files created: `BlazorMAS/Components/Weather/DailyForecastCard.razor`
Files changed: `BlazorMAS/Components/Pages/Weather.razor`, `BlazorMAS/Components/App.razor`, `BlazorMAS/Components/_Imports.razor`
Migration needed: no
Build check: ✅ 0 errors after 1 build (`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q`)
Assumptions:
- UC-02 (decision 3, "Heute" header): the skeleton gives `DailyForecastCard` only the two parameters, so the card identifies the today card by `CurrentConditions is not null` — the page passes `CurrentConditions` only for index 0 (critical code), which makes this equivalent to an index check.
- EC-02a: on provider failure the previous forecast is cleared (`_weatherForecast = null`) so the error alert is not shown next to stale cards; superseded-load behaviour ("keep previous data") is explicitly S09 scope.
Issues: none
Blockers: none — the slice's decision-7 blocker (local bootstrap-icons assets) is resolved by the human decision below.

## Bootstrap Icons (human decision, overrides slice blocker)

`App.razor` loads the stylesheet from the jsDelivr CDN instead of local assets, pinned to a released version:

- URL: `https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css`
- `integrity="sha384-XGjxtQfXaH2tnPFa9x+ruJTuLE3Aa6LhHSWRr1XeTyhezb4abCG4ccI5AkVDxqC+"` — **computed, not guessed**: the exact file was downloaded from jsDelivr and hashed with SHA-384 (base64).
- `crossorigin="anonymous"` included (required for SRI on cross-origin requests).
- Icon classes verified present in 1.11.3: `.bi-sun::before`, `.bi-cloud-sun::before`, `.bi-cloud::before`, `.bi-clouds::before`.
- `wwwroot/lib/bootstrap-icons/` was not touched.

## What was implemented

- `DailyForecastCard.razor`: card per decisions 3–6 — header "Heute" or German weekday/date (`de-DE`, `"dddd, dd.MM."`); cloud-cover icon + German label via private switch on `CloudCoverLevel`; "Aktuell x °C" only when `CurrentConditions` is set; "Min x °C / Max y °C"; "Wind bis x km/h" / "Böen bis y km/h"; "UV-Index x" + `SunscreenRecommendation.Text`; null `UvIndex` → "UV-Index: keine Angabe" with no recommendation (EC-02b). All numbers formatted `F0` with `CultureInfo.GetCultureInfo("de-DE")`.
- `Weather.razor`: injects `IWeatherForecastService` and `ILogger<Weather>`; `LoadWeatherForecastAsync` sets `_selectedLocation`, shows "Wetterdaten werden geladen …", calls `ViewForecastAsync`, catches `WeatherProviderUnavailableException` → logs a warning and shows `ERROR_MESSAGE` (EC-02a, decision 1). Heading renders `Name, Region, Country` with empty parts omitted (decision 2). Cards rendered in `row row-cols-1 row-cols-md-5 g-3` with the exact critical-code wiring (`@key`, `CurrentConditions` only for index 0). Error alert and data are independent `@if` blocks.
- `App.razor`: pinned CDN `<link>` with SRI after the bootstrap stylesheet (see above).
- `_Imports.razor`: added `@using BlazorMAS.Application.WeatherForecasts`, `@using BlazorMAS.Domain.Exceptions`, `@using BlazorMAS.Domain.WeatherForecasts`.

## Reference check

`BlazorMAS.csproj` references `BlazorMAS.Application` and `BlazorMAS.Infrastructure` — allowed for the UI layer (composition root). No new packages added.

Next: build-fixer
