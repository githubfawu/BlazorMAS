# Gate log — 20261107-weather-forecast

- R1 (S00, S01, S02): review: 2 critical, 2 high, 2 medium, 3 low | gate: "fix (a)" then "ok" — R1-01/R1-02 (UI uses Domain value objects/exception) accepted as planned exception (option a); ADR candidate, NOT created (needs human confirmation, list as open point). R1-04 fixed; R1-03 not fully resolved after fix round (delta review: still open), accepted open.
- R2 (S03, S04, S05): review: 0 critical/high, 3 medium, 6 low | gate: auto (no critical/high)
- R3 (S06, S07): review: 1 high (R3-01), 5 medium, 3 low | gate: "ok"
- R4 (S08, S09): review: 1 high (R4-01), 3 medium, 3 low | gate: "ok"
- Phase 5 security: 0 critical, 0 important, 5 suggestions | gate: auto (no critical/important)
- Phase 5 deferred issues: 27 medium/low + 3 accepted open highs | gate: "skip"

# Open points (skipped deferred issues / accepted open findings)

## Accepted open (high)
- R1-03 S02 ui LocationSearch.razor: OnSearchInputAsync complexity above limit (suggest StartNewSearch helper; stale check inside ApplyResults/ApplyUnavailable)
- R3-01 S06 tests: EC-02a lacks timeout + invalid-response cases
- R4-01 S09 tests: UC-03 test does not test a location change after a first forecast

## Security suggestions
- S-01 Location.cs: NaN passes range checks (use double.IsFinite)
- S-02 OpenMeteoLocationProvider logs provider result.Name (log index instead)
- S-03 OpenMeteoLocationProvider: MAX_RESULTS not enforced (Take)
- S-04 LocationSearch input lacks maxlength
- S-05 HTTP-client logging relies on default URI query redaction (.NET 9+), document it

## R1
- R1-05 inline error text const; R1-06 no URL-escape/HTTPS test; R1-07 no timeout/invalid-JSON tests; R1-08 duplicate Using item in Application.Tests csproj; R1-09 "Suche…" shown for too-short input

## R2
- R2-01 DailyForecast ctor has 7 params; R2-02 missing tests min>max/day count/consecutive dates; R2-03 rounding boundaries untested; R2-04 NaN/inf UvIndex untested; R2-05 no WindSpeedTests; R2-06 null entry in daily list -> NullReferenceException; R2-07 Temperature XML param name mismatch; R2-08 WindSpeed accepts +inf; R2-09 DateTime.Today in DailyForecastTests

## R3
- R3-02 cache hit may return another requester's Location; R3-03 MemoryCache has no SizeLimit; R3-04 request URI not asserted; R3-05 "exceptions never cached" untested; R3-06 inline format literals; R3-07 daily-array validation runs per day; R3-08 "SECURITY: review required" marker left in CachingWeatherForecastProvider; R3-09 no response size limit

## R4
- R4-02 stale-result guards in Weather.razor unreachable in tests; R4-03 UV index shown unrounded; R4-04 LoadWeatherForecastAsync borderline complexity; R4-05 "Heute" header depends on CurrentConditions; R4-06 test context disposed twice / SelectLocation drops task
- R4-07 HUMAN ACTION: copy bootstrap-icons (css + fonts/*.woff2/.woff) into BlazorMAS/wwwroot/lib/bootstrap-icons/ or cloud-cover icons will not render

# Results
Build: 0 errors/0 warnings. Tests: 53/53 passed (Domain 35, Application 4, Infrastructure 11, UI 3).
