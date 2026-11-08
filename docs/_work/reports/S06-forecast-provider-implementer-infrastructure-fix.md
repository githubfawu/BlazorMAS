✅ LAYER COMPLETE — S06-forecast-provider / infrastructure (mode=fix)
Files created: none
Files changed: BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs
Migration needed: no
Build check: ✅ 0 errors after 1 builds
Assumptions: `RequireDays` is generic (`T[]?`) because `daily.Time` is `string?[]`; `Require` has `double?` and `string?` overloads. Exception messages unchanged.
Issues: R3-01: fixed
Blockers: none
Next: build-fixer
