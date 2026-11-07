✅ LAYER COMPLETE — S02-search-location-ui / ui
Files created: BlazorMAS/Components/Weather/LocationSearch.razor
Files changed: BlazorMAS/Components/Pages/Weather.razor (template replaced per decision 7), BlazorMAS/Components/_Imports.razor (@using BlazorMAS.Components.Weather, BlazorMAS.Application.Locations, BlazorMAS.Domain.Locations)
Migration needed: no
Build check: ✅ 0 errors after 2 builds (first build: CS0246 missing using for WeatherProviderUnavailableException in LocationSearch.razor; fixed by adding @using BlazorMAS.Domain.Exceptions in the component — the slice file did not list that namespace in _Imports)
Assumptions: none
Blockers: none
Notes:
- LocationSearch.razor: skeleton contract kept (IDisposable, DEBOUNCE_MILLISECONDS = 300, [Parameter] EventCallback<Location> OnLocationSelected). Debounce uses the critical code verbatim; CTS cancelled+disposed before replacement and in Dispose(); stale searches ignored via the cancelled token.
- EC-01b: "Kein Ort gefunden" shown only after a search whose text passes LocationQuery.Create (≥ 2 chars) and returns empty.
- EC-01c: catches only WeatherProviderUnavailableException, logs a warning without the search text (decision 6), shows the German message from decision 5. Error alert and result list are independent @if blocks.
- EC-01d: result entries are buttons "Name, Region, Country" with Region omitted when null; click invokes OnLocationSelected and clears the list (decision 4).
- SECURITY: review required marker on the input handler (free text leaves the system).
- NavMenu already has a Weather entry — unchanged. Program.cs already calls AddApplication()/AddInfrastructure() — unchanged.
- Two CS8604 warnings reported in BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs (lines 63, 65) — other layer, left for build-fixer.
Next: build-fixer
