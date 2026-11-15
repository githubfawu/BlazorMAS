# Fix Report — S02-search-location-ui / infrastructure

## Issues
- R1-04: fixed — `FindLocationsAsync` mapping loop extracted into `private IReadOnlyList<Location> MapResults(List<GeocodingResult> results)` with per-entry validation in `private Location? TryCreateLocation(GeocodingResult result)`. Invalid entries are still skipped with `LogWarning` (no user input logged beyond the provider-returned `Name`), null-forgiving operators on `Name`/`Country` kept. `FindLocationsAsync` now ends with `return body?.Results is { } results ? MapResults(results) : [];`. Behaviour and tests unchanged.

## Files changed
- `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs`

## Build check
✅ 0 errors after 1 build (`dotnet build BlazorMAS.Infrastructure/BlazorMAS.Infrastructure.csproj -nologo -v q`)
