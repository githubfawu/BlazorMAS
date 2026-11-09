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
✅ 0 errors after 1 build (`dotnet build BlazorMAS.Application/BlazorMAS.Application.csproj -nologo -v q`, exit code 0)

## Assumptions
- none

## Implementation notes
- `LocationSearchService` is `public sealed` with primary ctor `(ILocationProvider locationProvider, ILogger<LocationSearchService> logger)` (decision 4).
- UC-01: raw text → `LocationQuery.Create` → provider lookup → returns domain `Location` value objects directly (decision 3, no DTOs).
- EC-01a: `LocationQuery.Create` returns `null` for null/whitespace/shorter-than-`MIN_LENGTH` input → service returns empty list without any provider call (verified by the `FakeLocationProvider` call-count test).
- EC-01b: provider returning no match → service returns the empty list as-is (hint rendering is S02).
- Decision 5: provider exceptions (incl. `OperationCanceledException`) are not caught in the service.
- Decision 6: raw search text is never logged — only query length and result count.
- `CancellationToken` is accepted and passed through to the provider in all async methods.

## Blockers
none

## Next
infrastructure (none for this slice) → ui
