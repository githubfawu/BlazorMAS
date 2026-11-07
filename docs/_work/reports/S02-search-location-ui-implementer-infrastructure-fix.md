# S02-search-location-ui — implementer (infrastructure), mode=fix

✅ LAYER COMPLETE — S02-search-location-ui / infrastructure (fix)
Files created: none
Files changed: BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs
Migration needed: no
Build check: ✅ 0 errors after 1 build
Issues:
- R1-01: fixed — moved the result-mapping loop into `private List<Location> MapResults(IReadOnlyList<GeocodingResult> results)`; removed the duplicate name/country pre-check and its log call (the `Location` constructor already validates and throws `ArgumentException`); replaced the catch filter with `catch (ArgumentException)` (covers `ArgumentOutOfRangeException`, which derives from it). Null `Name`/`Country` are mapped to `string.Empty` so the constructor's validation produces the same skip-with-warning behaviour. Behaviour unchanged: incomplete/invalid entries are still skipped with the same warning log, valid entries are mapped identically.
Assumptions: none
Blockers: none
Next: build-fixer
