✅ LAYER COMPLETE — S01-search-location / domain
Files created: BlazorMAS.Domain/Locations/Location.cs, BlazorMAS.Domain/Locations/LocationQuery.cs
Files changed: none
Migration needed: no
Build check: ✅ 0 errors after 1 builds
Assumptions: none — decisions 1 and 2 implemented verbatim (LocationQuery.Create trims, returns null below MIN_LENGTH, truncates above MAX_LENGTH; Location ctor throws ArgumentException for blank name/country, ArgumentOutOfRangeException for out-of-range coordinates, stores region/timeZone trimmed or null).
Issues: none
Blockers: none
Next: application
