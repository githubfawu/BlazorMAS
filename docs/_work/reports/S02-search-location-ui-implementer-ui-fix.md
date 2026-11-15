# Fix Report — S02-search-location-ui / ui (mode=fix)

## Issues
- R1-03: fixed — `OnSearchInputAsync` in `BlazorMAS/Components/Weather/LocationSearch.razor` refactored:
  - result assignment + no-results flag moved into `private void ApplyResults(IReadOnlyList<Location> results)`
  - warning log + error message moved into `private void ApplyUnavailable(Exception ex)`
  - the three `ReferenceEquals(_searchCts, cts)` checks replaced by `private bool IsCurrent(CancellationTokenSource cts) => ReferenceEquals(_searchCts, cts);`
  - behaviour unchanged (same stale-response guards, same German texts, same logging); UI's use of Domain types/exception left as accepted exception

## Build check
✅ 0 errors after 1 build (`dotnet build BlazorMAS.slnx`)

## Files changed
- `BlazorMAS/Components/Weather/LocationSearch.razor`
