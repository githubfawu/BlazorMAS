# S01-search-location — implementer report (application)

✅ LAYER COMPLETE — S01-search-location / application

## Files created
- `BlazorMAS.Application/Locations/ILocationProvider.cs`
- `BlazorMAS.Application/Locations/ILocationSearchService.cs`
- `BlazorMAS.Application/Locations/LocationSearchService.cs`

## Files changed
- `BlazorMAS.Application/DependencyInjection.cs` (registered `AddScoped<ILocationSearchService, LocationSearchService>()` in `AddApplication`)

## Migration needed
no

## Build check
✅ 0 errors after 1 build (`dotnet build BlazorMAS.Application/BlazorMAS.Application.csproj -nologo -v q`, EXIT=0)

## Assumptions
- none

## Notes
- `ILocationProvider` / `ILocationSearchService` match the `## Skeleton` block exactly (namespaces, signatures, `CancellationToken`).
- `LocationSearchService` is `public sealed` with primary ctor `(ILocationProvider, ILogger<LocationSearchService>)` per decision 4.
- UC-01: valid query → provider call, results returned directly (no DTOs, decision 3).
- EC-01a: `LocationQuery.Create` returns `null` for null/whitespace/<2 chars → service returns empty list without any provider call.
- EC-01b: provider returns empty list → service returns it as-is (empty result; the "Kein Ort gefunden" hint is rendered in S02).
- Decision 5: provider exceptions (incl. `OperationCanceledException`) are not caught in the service.
- Decision 6: raw search text is never logged — only input length (Debug) and query length + result count (Information).
- `ILocationProvider` is intentionally NOT registered in `AddApplication` — its implementation (Open-Meteo) arrives in S02 (infrastructure).

## Blockers
none

## Next
infrastructure (none for this slice) → tests
