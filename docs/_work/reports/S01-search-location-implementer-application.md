✅ LAYER COMPLETE — S01-search-location / application
Files created: BlazorMAS.Application/Locations/ILocationProvider.cs, BlazorMAS.Application/Locations/ILocationSearchService.cs, BlazorMAS.Application/Locations/LocationSearchService.cs
Files changed: BlazorMAS.Application/DependencyInjection.cs (AddScoped<ILocationSearchService, LocationSearchService>() in AddApplication, per decision 4)
Migration needed: no
Build check: ✅ 0 errors after 1 builds
Assumptions: none — EC-01a (LocationQuery.Create returns null → empty list, no provider call), EC-01b (provider result passed through; empty list = no match, hint rendered in S02), UC-01 (delegate to ILocationProvider) implemented directly from the slice decisions. Decision 5 honoured: provider exceptions incl. OperationCanceledException are not caught. Decision 6 honoured: only text/query lengths and result count are logged, never the raw search text.
Blockers: none
Next: build-fixer
