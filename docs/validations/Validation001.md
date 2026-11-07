---
title: "Validation 001 — Weather Forecast (Wetter-Seite)"
type: validation
plan_id: "20261107-weather-forecast"
feature_docs: "../features/20261107-weather-forecast/README.md"
date: 2026-11-07
validator: validator-blazor (AI-generated)
overall_score: 7
---

# Validation 001 — Weather Forecast (Wetter-Seite)

Sources: archived [requirements.md](../features/20261107-weather-forecast/requirements.md) and [plan.md](../features/20261107-weather-forecast/plan.md), slice files `docs/_work/slices/S00–S09`, agent reports `docs/_work/reports/*`, all source and test files, the feature docs, and the orchestrator run log you supplied. `docs/_work/` is gitignored, so those paths are plain text and not links.

## Scorecard

| Agent | Score | Headline |
|-------|-------|----------|
| implementer-blazor | 2/10 | The code is clean and follows the skeletons, but the implementer caused two Gate-3 fix cycles (R1-01, R3-01), both for method complexity |
| build-fixer | 9/10 | Deployed once (S02, 2 iterations). It fixed the warnings correctly, but its fix was not minimal: it repeated the `Location` validation |
| unit-tester-blazor | 8/10 | All 21 derived UC/EC tests are present and many edge-case rows exist. Two gaps: the EC-01c timeout test (R1-02) and untested `Location`/`LocationQuery` validation |
| documenter-blazor | 7/10 | The docs are complete, in the right place and within size budgets. `decisions.md` has broken ADR references and three claims the sources do not support |
| **Overall** | **7/10** | Mean of 2, 9, 8, 7 = 6.5, rounded up |

## Accepted decisions (not scored)

| ID | Source | Decision | Affected agents | Deviation it explains |
|----|--------|----------|-----------------|-----------------------|
| D1 | plan.md "Project Names"; decisions.md L84–L88 | Projects are named `BlazorMAS.*`, not `MAS_BlazorWebApp.*` | all | Project and namespace names differ from the instruction files |
| D2 | requirements.md "Technical Constraints" | Open-Meteo Geocoding + Forecast APIs, no key; no database or migrations | implementer, documenter | No EF Core/SQLite, no `IDbContextFactory`, no runbook migration step |
| D3 | slice S01 decision 3 | Services return domain types; no DTOs | implementer | Domain usings in `_Imports.razor`; ignores the blazor-components rule "Bind to DTOs" |
| D4 | plan.md open point 3; R1-05/R2-04 accepted (gate "skip") | Microsoft.Testing.Platform runner; test projects use `Microsoft.NET.Sdk` + MSTest with `EnableMSTestRunner` | unit-tester | Test projects do not use `MSTest.Sdk` |
| D5 | Human decision (run log S08); decisions.md L42–L49 | Bootstrap Icons 1.11.3 from jsDelivr with SRI | implementer | Overrides slice S08 decision 7 (local assets) |
| D6 | Run log Phase 5 "deferred issues skipped"; security gate "ok" | Every medium/low review finding and every security finding stays open | implementer, unit-tester | R1-03…R1-08, R2-01…R2-05, R3-02…R3-05, R4-02, S01-S…S07-S. Examples: NaN coordinates, place name logged, magic strings, no tests for `WeatherForecast` invariants or EC-02a timeout/malformed JSON |
| D7 | Run log R3: "partly resolved, accepted by human" | Remaining complexity in `OpenMeteoWeatherForecastProvider` is accepted | implementer | No further deduction beyond the R3-01 fix cycle |
| D8 | Run log R4: "R4-01 not fixed (accepted)" | Complexity of `LoadWeatherForecastAsync` is accepted | implementer | The extra `finally` gating in S09 |
| D9 | plan.md S08 "0 tests (UC-02 tests live in S04–S07)" | No bUnit tests for `DailyForecastCard` / `LocationSearch` | unit-tester | UI text for EC-01b, EC-01c, EC-02a and EC-02b is not tested |
| D10 | slice S01 decision 1 | `LocationQuery` truncates input longer than `MAX_LENGTH` and does not throw | implementer | No exception for long input |

## Not attributed (cause skeleton / requirement / environment — not scored)

| Fix ID | Slice/Layer | Cause | Defect |
|--------|-------------|-------|--------|
| R1-02 | S02/tests | skeleton (partly) | Slice S02 decision 8 named only "status 500 / throws `HttpRequestException`" as EC-01c test inputs. The run log says `cause=implementer`, but the implementer is not allowed to write tests ("Never: … test projects"), so the remaining share is moved to unit-tester (see its findings) |
| R2-01 | S05/domain | skeleton | The `DailyForecast` constructor with 7 parameters is prescribed by the S05 `## Skeleton` |
| R3-03 | S07/infrastructure | skeleton | "Cache key ignores time zone" is prescribed by S07 decision 2 and its critical code |
| S08 blocker | S08/ui | environment | `wwwroot/lib/bootstrap-icons/` was empty (plan open point 1); the human decided the fix (D5) |
| — | Phase 5 / docs | environment | `docs/_templates/` and `docs/adr/` do not exist, so the documenter could not copy templates. It reported this as `[TODO]` |
| — | all test runs | environment / agent file | The unit-tester and build-fixer agent files prescribe VSTest flags (`--nologo`, `--logger`) that MTP rejects |
| — | R3 fix round | orchestrator | build-fixer and unit-tester ran in parallel once, against the sequential rule. The orchestrator is not scored |

## Efficiency

| Batch | Fix cycles (implementer / other) | Strong calls | Local calls | Slice file chars written by planner (skeleton + critical) |
|-------|----------------------------------|--------------|-------------|------------------------------------------------------------|
| R1 (S00–S02) | 1 (R1-01) / 1 (R1-02: skeleton + unit-tester) | 2 (reviewer + delta) | n/a per batch | 3 705 (330 + 1 210 + 1 180 + 985) |
| R2 (S03–S05) | 0 / 0 | 1 | n/a per batch | 2 710 |
| R3 (S06–S07) | 1 (R3-01) / 0 | 2 (reviewer + delta) | n/a per batch | 3 120 |
| R4 (S08–S09) | 0 / 0 | 1 | n/a per batch | 1 870 |
| Phase 5 | 0 / 0 | 1 (security) | — | — |
| **Total** | **2 / 1** | **7** | **~47** (implementer ~22, build-fixer ~13, unit-tester ~11, documenter 1) | **11 405** |

## implementer-blazor — 2/10

### Strengths
- The dependency rule holds. Domain references nothing, Application references only Domain, and Infrastructure references Application and Domain ([BlazorMAS.Infrastructure.csproj](../../BlazorMAS.Infrastructure/BlazorMAS.Infrastructure.csproj)). Components inject only Application interfaces.
- Skeleton names, signatures and constants were kept. The critical code for S02, S06 and S07 was copied verbatim (for example the URL and error mapping in [OpenMeteoLocationProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs#L29-L47) and the cache key and freshness logic in [CachingWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/WeatherForecasts/CachingWeatherForecastProvider.cs#L24-L39)).
- No `TODO` or `NotImplementedException` is left. Value objects are `sealed record` with guard clauses. Public APIs have XML docs. Every security-sensitive spot carries `// SECURITY: review required`.
- DDD names match the glossary 1:1. Logging uses structured templates, and the search text is never logged ([LocationSearchService.cs](../../BlazorMAS.Application/Locations/LocationSearchService.cs#L27-L37)).
- In S09 the implementer combined the `_loading` flag from S08 with the S09 critical code without breaking EC-03a ([Weather.razor](../../BlazorMAS/Components/Pages/Weather.razor#L92-L98)). The extra `finally` was necessary, not an arbitrary deviation (D8).

### Findings
| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| I1 | 🔴 critical | Run log R1; `S02-…-implementer-infrastructure-fix.md` | Rework needed (Gate-3 fix cycle, `cause=implementer`) | R1-01: method complexity in `OpenMeteoLocationProvider`. The implementer's first version had the HTTP call, the result loop and a redundant catch filter (`ArgumentException or ArgumentOutOfRangeException`) in one method. The build-fixer's added guard raised the complexity further (see B1), but the main cause was the implementer's design | −3 |
| I2 | 🔴 critical | Run log R3; [OpenMeteoWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs#L65-L96) | Rework needed (Gate-3 fix cycle, `cause=implementer`) | R3-01: the complexity of `MapForecast` / `HasCompleteDailyData` caused a second fix cycle. The slice prescribed no structure for this code. The R1-01 lesson was not applied in S06 | −3 |
| I3 | 🟡 medium | [LocationSearch.razor](../../BlazorMAS/Components/Weather/LocationSearch.razor#L99-L100), [Weather.razor](../../BlazorMAS/Components/Pages/Weather.razor#L114-L115) | Maintainability (duplication, SRP) | `FormatDisplayName` exists twice with identical code. The S08 implementer had LocationSearch.razor as its Reference file and copied the method instead of reusing it | −1 |
| I4 | 🟡 medium | [OpenMeteoWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs#L74), [L93](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs#L93); [Weather.razor](../../BlazorMAS/Components/Pages/Weather.razor#L89) | logging.instructions: "Log exceptions once at the boundary that handles them; do not log-and-rethrow" | The provider logs a warning and then throws `WeatherProviderUnavailableException`. The page catches it and logs again, so one failure produces two warnings | −1 |
| I5 | ⚪ low | `S02-…-build-fixer.md` (CS8604 at OpenMeteoLocationProvider.cs:63,65) | Rework needed | `result.Name` / `result.Country` (`string?`) were passed to non-nullable parameters. These were warnings, not errors, and the implementer agent file says "Ignore warnings — build-fixer handles them", so this is not deducted as a build error | 0 |
| I6 | ⚪ low | [OpenMeteoWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs#L103-L117) | csharp-conventions (null safety) | Ten null-forgiving `!` operators in `MapDailyForecast`. `HasCompleteDailyData` already checks the values, but the compiler cannot see that link | 0 |
| I7 | ⚪ low | e.g. [DependencyInjection.cs](../../BlazorMAS.Infrastructure/DependencyInjection.cs#L30), [WeatherForecastService.cs](../../BlazorMAS.Application/WeatherForecasts/WeatherForecastService.cs#L10) | csharp-conventions (comments) | Comments point to "S07 decision 5", "decision 3" and so on, which live in the gitignored `docs/_work/slices`. The references break once the feature is archived | 0 |
| I8 | ⚪ low | [LocationSearch.razor](../../BlazorMAS/Components/Weather/LocationSearch.razor#L2) | Maintainability | `@using BlazorMAS.Domain.Exceptions` is redundant since S08 added it to `_Imports.razor` | 0 |

### Rationale
10 − 3 − 3 − 1 − 1 = **2**. The code itself is good: clean layering, faithful skeleton adherence, solid domain validation and XML docs. Without I1 and I2 the score would be 8. The validator rule scores every Gate-3 fix cycle caused by the implementer as critical, because each one costs strong-model calls. Both cycles had the same root cause, method complexity, and the implementer did not apply the R1 lesson in S06.

## build-fixer — 9/10

### Deployment statistics
| Slice | Iterations | Fixes | Error codes | Escalated |
|-------|-----------|-------|-------------|-----------|
| S00, S01, S03–S09 | 1 each | 0 | — | no |
| S02-search-location-ui | 2 (+1 verification run) | 1 (2 locations) | CS8604 ×2 (warnings) | no |
| Phase 5 (full) | 1 | 0 | — | no |

### Findings
| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| B1 | 🟡 medium | `S02-…-build-fixer.md` (OpenMeteoLocationProvider.cs:63,65); `S02-…-implementer-infrastructure-fix.md` | build-fixer: "Minimal fix: change as little as possible" | To fix CS8604, the build-fixer added an explicit name/country guard with a warning log and `continue`, which repeats the validation the `Location` constructor already does. A smaller fix (`?? string.Empty`, as the R1-01 fix later used) was available. The R1-01 fix removed the added block as a "duplicate pre-check" | −1 |

No `#pragma`, no commented-out code, no `!` shortcut, and no inner→outer reference was added. It reached 0 errors and 0 warnings without escalation. Attribution: 1 of 1 fix was caused by the implementer (I5), and 0 by environment.

### Rationale
10 − 1 = **9**. The build-fixer was effective and kept to the correct layer. The one finding is a fix that went further than needed and added to the R1-01 complexity.

## unit-tester-blazor — 8/10

### UC/EC coverage matrix
| ID | Test | Happy / Edge | Status |
|----|------|--------------|--------|
| UC-01 | `LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations`, `…_WithPostalCode_…` ([LocationSearchServiceTests.cs](../../BlazorMAS.Application.Tests/Locations/LocationSearchServiceTests.cs)) | Happy | ✅ |
| EC-01a | `LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall` | Edge | ✅ |
| EC-01b | `LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult` | Edge | ✅ |
| EC-01c | `LocationSearch_EC01c_WhenProviderUnavailable_…`, `…_WhenProviderThrowsHttpRequestException_…`, `…_WhenProviderTimesOut_…` (timeout added in R1) ([OpenMeteoLocationProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoLocationProviderTests.cs)) | Edge | ✅ |
| EC-01d | `LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry` | Edge | ✅ |
| UC-02 | `WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts`, `…_Today_IncludesCurrentTemperatureInCelsius` ([OpenMeteoWeatherForecastProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoWeatherForecastProviderTests.cs)); `CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel` (8 rows); `DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh` | Happy (+ boundaries) | ✅ |
| EC-02a | `WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException` | Edge | ✅ (HTTP 500 only; D6/R3-04) |
| EC-02b | `DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation` (+ null UV mapping asserted in the UC-02 provider test) | Edge | ✅ |
| EC-02c | `WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain` ([CachingWeatherForecastProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/WeatherForecasts/CachingWeatherForecastProviderTests.cs)) | Edge | ✅ |
| EC-02d | `WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain` (exactly at `CacheDuration`) | Edge / boundary | ✅ |
| UC-03 | `WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation` ([WeatherPageTests.cs](../../BlazorMAS.Tests/Components/Pages/WeatherPageTests.cs)) | Happy | ✅ |
| EC-03a | `WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse` | Edge / concurrency | ✅ |
| EC-03b | `WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData` | Edge | ✅ |
| UC-04 | `SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel` (14 rows incl. rounding) ([SunscreenRecommendationTests.cs](../../BlazorMAS.Domain.Tests/WeatherForecasts/SunscreenRecommendationTests.cs)) | Happy | ✅ |
| EC-04a | `UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel` (4 boundary pairs) | Edge / boundary | ✅ |
| EC-04b | `SunscreenRecommendation_EC04b_WhenUvIndexUnknown_ReturnsNoRecommendation` | Edge | ✅ |
| EC-04c | `UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException` (negative, NaN, ±∞) | Edge | ✅ |

All 21 derived names are present and unchanged. Additional edge tests exist for `CloudCover` (out of range), `WindSpeed` (negative/NaN) and `Temperature` ([CloudCoverTests.cs](../../BlazorMAS.Domain.Tests/WeatherForecasts/CloudCoverTests.cs)). Most tests cover edge cases rather than the happy path. Assertions check state and exact exception types (`ThrowsExactly[Async]`, inner exception type). The fakes are hand-written (`FakeHttpMessageHandler`, `FakeTimeProvider`, TCS-based `FakeWeatherForecastService`), loggers use `NullLogger`, and there are no `.Result`, `.Wait()` or `[Ignore]`.

### Findings
| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| U1 | 🟡 medium | Run log R1-02; [OpenMeteoLocationProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoLocationProviderTests.cs#L64-L77) | unit-tester rule "Every UC-* and EC-* … must have a test"; EC-01c condition "unreachable / timeout / error" | The S02 run tested only "error" and "unreachable", not the timeout alternative named in the EC-01c row. The test arrived only through a Gate-3 fix cycle. This is shared with the skeleton (decision 8), so it is medium, not critical | −1 |
| U2 | 🟡 medium | [LocationQuery.cs](../../BlazorMAS.Domain/Locations/LocationQuery.cs#L24-L43), [Location.cs](../../BlazorMAS.Domain/Locations/Location.cs#L31-L60), [WeatherForecastService.cs](../../BlazorMAS.Application/WeatherForecasts/WeatherForecastService.cs#L25-L37) | testing-requirements "Domain: invariants and value-object validation; Application: service behaviour against fakes" | Untested: the `LocationQuery` length limit and trimming (the security-relevant limit from S01), the `Location` constructor validation, and `WeatherForecastService` (null guard and delegation). No accepted finding covers these, unlike the `WeatherForecast` invariants (R2-03, D6) | −1 |
| U3 | ⚪ low | [BlazorMAS.csproj](../../BlazorMAS/BlazorMAS.csproj#L10-L13) | Scope | The S09 run added `InternalsVisibleTo` to the production project, saying it was needed "to render the internal Razor components". Razor components are generated `public` and the fakes are internal to the test project, so the need is unproven `[ASK USER: still needed?]` | 0 |
| U4 | ⚪ low | `S09-change-location-unit-tester.md` | Stability | The S09 run created a duplicate `BlazorMAS.slnx` entry and then removed it itself | 0 |
| U5 | ⚪ low | [OpenMeteoWeatherForecastProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoWeatherForecastProviderTests.cs#L88); [CloudCoverTests.cs](../../BlazorMAS.Domain.Tests/WeatherForecasts/CloudCoverTests.cs#L8) | Test hygiene | `today.UvIndex!.Value` uses null-forgiving instead of `Assert.IsNotNull`. A doc comment points to "S07" for the UI, which is actually S08 (the slice text copied the error) | 0 |

### Rationale
10 − 1 − 1 = **8**. Coverage is broad, the tests use many edge-case and boundary rows, the EC-03a race test with `TaskCompletionSource` is deterministic, and every test was green on the first run. The deductions are the EC-01c timeout gap that needed a fix cycle and missing validation tests for the S01 types.

## documenter-blazor — 7/10

### Completeness checklist
| Artefact | Expected location | Present | Notes |
|----------|-------------------|---------|-------|
| README.md | docs/features/20261107-weather-forecast/ | ✅ | 99/150 lines; the test table matches `full-unit-tester.md` (48/4/9/3 = 64) |
| architecture.md | same | ✅ | 102/120 lines; the Key Domain Entities table has one row per Domain file |
| decisions.md | same | ✅ | 93/200 lines; one entry each for R1, R2, R3, R4, the security review and the deferred gate |
| requirements.md (archived) | same | ✅ | `archived: true`, `archived_date`; moved, no longer in `docs/_work/` |
| plan.md (archived) | same | ✅ | `archived: true`, `archived_date` |
| obstacles.md | same (required, because `fix:` cycles occurred) | ✅ | R1, R3, Bootstrap Icons, MTP |
| runbook.md | same (a real operational step exists: MTP test command) | ✅ | No secrets |
| ADRs | docs/adr/ | — | 3 suggested, pending human confirmation (correctly not created) |
| Templates | docs/_templates/ | ❌ (environment) | Missing in the repo; reported as `[TODO]` |

### Findings
| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| DOC1 | 🟡 medium | [decisions.md](../features/20261107-weather-forecast/decisions.md#L49), [L74](../features/20261107-weather-forecast/decisions.md#L74), [L81](../features/20261107-weather-forecast/decisions.md#L81) | Accuracy / links | Three "Related ADR: see README.md — ADR suggested, awaiting confirmation" lines point to a README that has no ADR or pending-ADR section | −1 |
| DOC2 | 🟡 medium | [decisions.md](../features/20261107-weather-forecast/decisions.md#L73) | Anti-hallucination: every claim traces to a source | "Human decision; `MSTest.Sdk` is incompatible with the pinned runner". `S01-search-location-unit-tester.md` shows the unit-tester itself added `OutputType`/`EnableMSTestRunner` to a `dotnet new mstest` project. No human gate text and no failed MSTest.Sdk attempt is on record | −1 |
| DOC3 | 🟡 medium | [decisions.md](../features/20261107-weather-forecast/decisions.md#L78), [L24](../features/20261107-weather-forecast/decisions.md#L24) | Accuracy | L78 says "External provider was undecided in requirements' constraints", but requirements.md names Open-Meteo explicitly. L24 says "No critical/high blocker remained after R1–R3", which the same file contradicts: R3-01 high was only partly fixed and R4-01 high is open | −1 |
| DOC4 | ⚪ low | [architecture.md](../features/20261107-weather-forecast/architecture.md#L89) | Accuracy | The sequence diagram uses `GetForecastAsync`; the real method is `GetWeatherForecastAsync` | 0 |
| DOC5 | ⚪ low | [obstacles.md](../features/20261107-weather-forecast/obstacles.md#L35) | Completeness | The R1 root cause is vague ("a complexity issue … missing timeout test") and names no file or method | 0 |
| DOC6 | ⚪ low | [runbook.md](../features/20261107-weather-forecast/runbook.md#L36) | Accuracy | The per-project command `dotnet test --project … --no-build --no-progress` has no recorded run behind it | 0 |

### Rationale
10 − 3 = **7**. Location, completeness, frontmatter, size budgets and confidentiality all meet the rules. The test numbers are correct, and the missing templates and ADRs were handled openly. The deductions are for `decisions.md` content that cannot be traced to a source or contradicts the sources.

## Recommendations

1. In [implementer-blazor.agent.md](../../.github/agents/implementer-blazor.agent.md), add a complexity self-check next to "max 80 lines" (for example cyclomatic complexity ≤ 5; split HTTP, validation and mapping into private methods) plus "no log-and-throw". Both fix cycles were complexity findings.
2. In [build-fixer.agent.md](../../.github/agents/build-fixer.agent.md), under "Nullable warning", prefer the smallest null-coalescing fix that reuses existing domain validation, and do not add new guard, log or `continue` branches.
3. In [unit-tester-blazor.agent.md](../../.github/agents/unit-tester-blazor.agent.md), require one test per alternative in an EC condition ("unreachable / timeout / error"). Also replace the VSTest commands in Step 4 with MTP-compatible ones (`--no-progress`, no `--logger`) and align Step 2 with D4.
4. In [documenter-blazor.agent.md](../../.github/agents/documenter-blazor.agent.md), allow `source: human` only with literal gate text, and add a "Pending ADRs" section to the README when ADRs are suggested. Also create `docs/_templates/` (feature-documentation skill).
5. In [planner-blazor.agent.md](../../.github/agents/planner-blazor.agent.md), make slice test decisions list every failure mode of the EC row (S02 decision 8 omitted timeout). Shared UI helpers such as the location display name should get a single file in `## Files per Layer`.
