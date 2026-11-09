---
title: "Validation 001 — Weather Forecast (Wetter-Seite)"
type: validation
plan_id: "20261107-weather-forecast"
feature_docs: "../features/20261107-weather-forecast/README.md"
date: 2026-11-09
validator: validator-blazor (AI-generated)
overall_score: 7
---

# Validation 001 — Weather Forecast (Wetter-Seite)

## Scorecard

| Agent | Score | Headline |
|-------|-------|----------|
| implementer-blazor | 4/10 | Followed skeletons closely and needed 0 Gate-3 fix cycles, but 2 nullable defects needed build-fixer, 2 provider methods exceed the complexity limit, and the user-chosen Location name is logged |
| build-fixer | 10/10 | 2 minimal, root-cause null-guard fixes, each done in 1 iteration; final full build had 0 errors and 0 warnings |
| unit-tester-blazor | 4/10 | All 21 derived UC/EC test names exist (49/49 green), but domain invariants and slice decisions are mostly untested and the EC-03b data assertion always passes |
| documenter-blazor | 9/10 | Complete, correctly placed and archived; Key Domain Entities lists file paths as code spans instead of links |
| **Overall** | **7/10** | Mean of 4 deployed agents (6.75, rounded) |

How gate acceptance was treated: the human gates (`ok`/`auto`/`skip`) mean no fix cycles were run. They are **not** design decisions that make the open findings correct. A finding still counts against the agent that caused it. It is only excluded when a slice file or plan prescribed it (see "Not attributed").

## Accepted decisions (not scored)

| ID | Source | Decision | Affected agents | Deviation it explains |
|----|--------|----------|-----------------|------------------------|
| D1 | `docs/_work/slices/S01-search-location.md` Decisions #3 | Services return Domain value objects directly; no DTOs | implementer | UI imports and binds Domain types (`_Imports.razor`, `Weather.razor`, `DailyForecastCard.razor`) despite the "bind to DTOs" rule in [blazor-components](../../.github/instructions/blazor-components.instructions.md) and [ui.md](../../.github/implementer-layers/ui.md); review findings R1-03 and R4-06; the ADR is suggested and awaiting confirmation |
| D2 | `S00-setup.md` Skeleton + run_log S00/ui | `AddInfrastructure(this IServiceCollection services)` without `IConfiguration` | implementer | [Program.cs](../../BlazorMAS/Program.cs#L17) differs from the `ui.md` example `AddInfrastructure(builder.Configuration)` |
| D3 | [plan.md](../features/20261107-weather-forecast/plan.md) Tech Stack ("ORM: none") | No persistence, EF Core, SQLite or migrations | implementer, unit-tester, documenter | The EF Core/SQLite parts of `infrastructure.md` and the testing rules don't apply; no migration runbook |
| D4 | plan.md S08 ("0 tests") + S09 scope | UI behaviour tests only for UC-03 (S09) | unit-tester | No bUnit tests for the UI rendering of EC-01b, EC-01c, EC-02a and EC-02b (R4-03/R4-05 themes) |
| D5 | `S02-search-location-ui.md` Decisions #8, `S06-forecast-provider.md` Decisions #6 | EC-01c/EC-02a fixtures prescribed: status 500 / `HttpRequestException` | unit-tester | No timeout or malformed-JSON test for EC-01c/EC-02a (R1-01) |
| D6 | `S03-sunscreen-recommendation.md` Decisions #4, `S08-view-forecast-ui.md` Decisions #3–6 | Exact German texts are prescribed inline | implementer | Literal texts in `SunscreenRecommendation.cs` and `DailyForecastCard.razor` aren't magic-string findings |
| D7 | `S01-search-location.md` Decisions #1 | `LocationQuery.Create` returns `null` and doesn't throw | implementer, unit-tester | No exception for short queries |
| D8 | requirements.md Context; plan.md Project Names | On-disk names are `BlazorMAS.*`, not `MAS_BlazorWebApp.*` | all | Project and namespace naming |
| D9 | decisions.md gate log | R1/R3/R4/security gates `ok`, R2 `auto`, 36 deferred `skip` | all | No Gate-3 fix cycles and no `obstacles.md` |

## Not attributed (cause skeleton / requirement / environment — not scored)

| Fix ID | Slice/Layer | Cause | Defect |
|--------|-------------|-------|--------|
| SEC-S02/S03 | S02, S06 / infrastructure | skeleton | The exception filter `HttpRequestException or JsonException` is the **verbatim** critical code from S02 (S06 Decisions #4 says "exactly as in"). The `InvalidOperationException`/`NotSupportedException` gap comes from the slice file ([OpenMeteoLocationProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs#L40), [OpenMeteoWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs#L49)) |
| — | S07 / infrastructure | skeleton | Null-forgiving `cached!` in [CachingWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/WeatherForecasts/CachingWeatherForecastProvider.cs#L27) is verbatim critical code |
| — | S07 / infrastructure | skeleton | The cache key ignores `TimeZone` (deferred theme). It follows S07 Decisions #2 ("coordinates only") |
| R2-05 | S05 / domain | skeleton | `DailyForecast` ctor with 7 parameters is prescribed by the S05 skeleton |
| R1-01 | S02 / tests | skeleton | Missing EC-01c timeout/JSON tests. The fixtures were prescribed by S02 Decisions #8 (see D5). Reattributed from the run log's "known gaps" |
| R4-01 | S08 / ui | environment | Bootstrap Icons assets missing in `wwwroot/lib/bootstrap-icons/` (plan Open Point 1) |
| — | S02 / unit-tester | environment | First call returned no response; the retry succeeded |
| — | Phase 5 / documenter | environment | First call returned no response; the retry succeeded |
| — | S07 / infrastructure | environment | 2 own build iterations (`Microsoft.Extensions.Caching.Abstractions` namespace, `TryAddSingleton` using). Fixed within the implementer's 3-build budget |

## Efficiency

| Batch | Fix cycles (implementer / other) | Strong calls | Local calls | Slice file chars written by planner (skeleton + critical) |
|-------|----------------------------------|--------------|-------------|------------------------------------------------------------|
| R1 (S00–S02) | 0 Gate-3; 1 build-fixer fix (implementer) / 0 | 1 | 15 (impl 9, bf 3, ut 3 incl. 1 failed) | 2 720 + 985 |
| R2 (S03–S05) | 0 / 0 | 1 | 9 (impl 3, bf 3, ut 3) | 2 710 + 0 |
| R3 (S06–S07) | 0 Gate-3; 1 build-fixer fix (implementer) / 0 | 1 | 7 (impl 3, bf 2, ut 2) | 2 000 + 1 120 |
| R4 (S08–S09) | 0 / 0 | 1 | 5 (impl 2, bf 2, ut 1) | 700 + 1 170 |
| Phase 5 | 0 / 0 | 1 (security) | 4 (bf 1, ut 1, doc 2 incl. 1 failed) | — |
| **Total** | **0 Gate-3 cycles; 2 build fixes (implementer)** | **5** | **40** | **8 130 + 3 275** |

## implementer-blazor — 4/10

### Strengths
- No `NotImplementedException`, `TODO` or `#pragma` left in any source file. All skeleton names, signatures and constants are unchanged.
- Critical code was copied verbatim: geocoding URL and error mapping, culture-safe forecast URL, cache key and freshness check, and `LoadWeatherForecastAsync` with latest-wins (in [Weather.razor](../../BlazorMAS/Components/Pages/Weather.razor#L59-L83)).
- Good additions beyond the skeleton: the `finally` in `LoadWeatherForecastAsync` clears `_loading` only for the current CTS, so a superseded load doesn't hide the spinner.
- Infrastructure checklist met: InvariantCulture formatting and parsing, `Uri.EscapeDataString`, caller cancellation is rethrown and not mapped, and "no results" returns an empty list.
- Domain invariants follow the decisions (e.g. `UvIndex` rejects NaN/∞, `WeatherForecast` checks consecutive dates and keeps a read-only copy). All public types have XML docs. Glossary names are used 1:1.
- 0 Gate-3 fix cycles across 4 review batches.

### Findings

| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| I1 | 🟠 high | [OpenMeteoWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs#L65-L101) | Maintainability: complexity (reviewer table: complexity > 5 = high) | `MapForecast` has cyclomatic complexity ≈ 13 (R3-01): a 9-clause guard, a loop, a null check and a ternary. Per-field validation wasn't extracted into helpers. The method was designed by the implementer; the skeleton only names the contract | −2 |
| I2 | 🟡 medium | [OpenMeteoLocationProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs#L26-L75) | Maintainability: complexity | `FindLocationsAsync` has complexity ≈ 10 (R1-02). Rated medium instead of high because about 4 branches come from verbatim critical code (catch filters) and the build-fixer null guard | −1 |
| I3 | 🟡 medium | [OpenMeteoLocationProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs#L59-L63) / run_log S02 | Rework: build-fixer needed (`cause=implementer`) | CS8604 ×2: nullable `Name`/`Country` passed to the non-nullable `Location` ctor | −1 |
| I4 | 🟡 medium | [OpenMeteoWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs#L84-L88) / run_log S06 | Rework: build-fixer needed (`cause=implementer`) | CS8604: `Time` was typed as `string?[]?`, which S06 Decisions #1 did not require (it covers only numeric arrays). The critical-code `ParseExact(daily.Time[i], …)` then raised a warning. Cause confirmed as implementer | −1 |
| I5 | 🟡 medium | [WeatherForecastService.cs](../../BlazorMAS.Application/WeatherForecasts/WeatherForecastService.cs#L23-L26) | [application.md](../../.github/implementer-layers/application.md) checklist "User input is never logged" (SEC-S01) | Logs `location.Name` (the user-selected Location, derived from the search text) at Information level | −1 |
| I6 | ⚪ low | [LocationSearch.razor](../../BlazorMAS/Components/Weather/LocationSearch.razor#L85) | csharp-conventions "No magic strings" | The EC-01c error text is assigned inline, while `Weather.razor` uses an `ERROR_MESSAGE` constant for the same pattern (inconsistent) | 0 |
| I7 | ⚪ low | [DailyForecastCard.razor](../../BlazorMAS/Components/Weather/DailyForecastCard.razor#L1) | Clean code | Unused `@using System.ComponentModel` | 0 |
| I8 | ⚪ low | [DailyForecastCard.razor](../../BlazorMAS/Components/Weather/DailyForecastCard.razor#L46) | Skeleton adherence (S08 Decisions #3 "Heute for index 0") | `IsToday` is inferred from `CurrentConditions is not null` instead of the day index. Same behaviour today, but couples the header to an unrelated parameter | 0 |
| I9 | ⚪ low | [Weather.razor](../../BlazorMAS/Components/Pages/Weather.razor#L50) | Critical code verbatim | `_errorMessage` from the S09 critical code was renamed to `_error`. Behaviour is unchanged | 0 |
| I10 | ⚪ low | [DependencyInjection.cs](../../BlazorMAS.Infrastructure/DependencyInjection.cs#L11-L13) | xml-documentation | `DependencyInjection`/`AddInfrastructure` have no `<summary>`. The names are self-explanatory, so low | 0 |

### Rationale
10 − 2 (I1) − 1 (I2) − 1 (I3) − 1 (I4) − 1 (I5) = **4**. Structure, skeleton adherence and documentation are strong, and no Gate-3 fix was needed. The score is pulled down by recurring nullable-safety slips in self-designed JSON mapping code (2 slices needed build-fixer), by two over-complex provider methods, and by a logging privacy issue. Logging the Location name with structured templates is otherwise correct. The UI's use of Domain types (D1) and the exception-filter gap (skeleton) are not deducted.

## build-fixer — 10/10

### Deployment statistics

| Slice | Iterations | Fixes | Error codes | Escalated |
|-------|------------|-------|-------------|-----------|
| S00, S01, S03, S04, S05, S07, S08, S09 | 1 | 0 | — | no |
| S02-search-location-ui | 1 | 1 | CS8604 ×2 | no |
| S06-forecast-provider | 1 | 1 | CS8604 | no |
| Phase 5 (full) | 1 | 0 | — (0 errors / 0 warnings) | no |

### Findings

| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| B1 | ⚪ low | [OpenMeteoLocationProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoLocationProvider.cs#L59-L63) | Fix quality | The guard duplicates the `Location` ctor validation and adds 2 branches to an already complex method (I2). Behaviour is preserved (invalid entries were skipped before, via `catch (ArgumentException)`), with no `!` and no pragma, so this is acceptable | 0 |
| B2 | ⚪ low | [OpenMeteoWeatherForecastProvider.cs](../../BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs#L84-L88) | Fix quality | `nameof(daily)` as paramName for an element of `daily.Time` is slightly imprecise. Otherwise the fix follows the existing `RequireValue` pattern and S06 Decisions #2 (missing value → `WeatherProviderUnavailableException`) | 0 |

Attribution: 2 of 2 fixes were implementer mistakes (counted under I3 and I4) and 0 were environment issues. No layer violations and no added project references.

### Rationale
Both fixes are minimal, keep the behaviour, and stay in the right layer. Each took a single iteration, with no escalations and no suppression shortcuts. Final full build: 0 errors, 0 warnings ([full-build-fixer.md](../_work/reports/full-build-fixer.md)). Score **10**.

## unit-tester-blazor — 4/10

### UC/EC coverage matrix

| ID | Test | Happy / Edge | Status |
|----|------|--------------|--------|
| UC-01 | `LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations`, `…_WithPostalCode_…` ([LocationSearchServiceTests.cs](../../BlazorMAS.Application.Tests/Locations/LocationSearchServiceTests.cs)) | Happy | ✅ |
| EC-01a | `LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall` | Edge | ✅ |
| EC-01b | `LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult` | Edge | ✅ |
| EC-01c | `LocationSearch_EC01c_WhenProviderUnavailable_…` + `…_WhenNetworkFails_…` ([OpenMeteoLocationProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoLocationProviderTests.cs)) | Edge | ✅ (500 + network; timeout per D5 not required) |
| EC-01d | `LocationSearch_EC01d_WhenNamesAreAmbiguous_IncludesRegionAndCountry` | Edge | ✅ |
| UC-02 | `WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts`, `…_Today_IncludesCurrentTemperatureInCelsius` ([OpenMeteoWeatherForecastProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoWeatherForecastProviderTests.cs)) | Happy | ✅ |
| UC-02 (cloud) | `CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel` (8 boundary rows) | Happy + boundaries | ✅ |
| UC-02 (wind) | `DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh` | Happy | ✅ |
| EC-02a | `WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException` | Edge | ✅ |
| EC-02b | `DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation` | Edge | ✅ |
| EC-02c | `WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain` | Edge | ✅ |
| EC-02d | `WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain` (exact boundary = `CacheDuration`) | Edge | ✅ |
| UC-03 | `WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation` | Happy | ✅ |
| EC-03a | `WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse` | Edge | ✅ |
| EC-03b | `WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData` | Edge | ⚠️ weak data assertion (U2) |
| UC-04 | `SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel` (10 rows) | Happy | ✅ |
| EC-04a | `UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel` (8 rows) | Edge | ⚠️ integers only (U1) |
| EC-04b | `SunscreenRecommendation_EC04b_WhenUvIndexUnknown_ReturnsNoRecommendation` | Edge | ✅ |
| EC-04c | `UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException` (3 rows) | Edge | ✅ |

All 21 derived test names exist. Totals 4 (Application) + 8 (Infrastructure) + 34 (Domain) + 3 (bUnit) = 49, which matches [full-unit-tester.md](../_work/reports/full-unit-tester.md).

### Findings

| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| U1 | 🟠 high | [BlazorMAS.Domain.Tests/WeatherForecasts](../../BlazorMAS.Domain.Tests/WeatherForecasts/SunscreenRecommendationTests.cs#L59-L69) | [testing-requirements](../../.github/instructions/testing-requirements.instructions.md) Coverage: "Domain: invariants and value-object validation" | Systematic gap (R2-02..04). Untested: `WindSpeed` negative/NaN (S04 #3), `CloudCover` outside 0–100 (S04 #1), `Location` ctor validation (S01 #2), `LocationQuery` trim/`MAX_LENGTH` (S01 #1), `DailyForecast` min > max and nulls (S05 #1), `WeatherForecast` count/consecutive dates (S05 #2), `UvIndex` NaN/∞ (S03 #2). Also missing: rounding of provider decimals (S03 #1, e.g. 2.5 → Moderate), which is the real-data path of EC-04a | −2 |
| U2 | 🟠 high | [WeatherPageTests.cs](../../BlazorMAS.Tests/Components/Pages/WeatherPageTests.cs#L158) | Assertion strength | `Assert.IsTrue(cut.Markup.Contains("10"))` always passes because the de-DE card header for 2026-11-10 ("…, 10.11.") contains "10". The "keeps previous data" half of EC-03b is not verified (R4-02); only the heading is | −2 |
| U3 | 🟡 medium | [OpenMeteoWeatherForecastProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoWeatherForecastProviderTests.cs) | Beyond the happy path / slice decisions | No test for S06 Decisions #2 (null value or wrong array length → `WeatherProviderUnavailableException`), caller cancellation rethrow, or `JsonException` mapping (R3-07/08) | −1 |
| U4 | 🟡 medium | `BlazorMAS.Application.Tests/` (no `WeatherForecasts/` tests); [CachingWeatherForecastProviderTests.cs](../../BlazorMAS.Infrastructure.Tests/WeatherForecasts/CachingWeatherForecastProviderTests.cs) | testing-requirements "Application: service behaviour against fakes" | `WeatherForecastService` has no tests (null location → `ArgumentNullException`, S06 #5). "Exceptions are never cached" (S07 #4) is untested | −1 |
| U5 | ⚪ low | [DailyForecastTests.cs](../../BlazorMAS.Domain.Tests/WeatherForecasts/DailyForecastTests.cs#L19) | testing-requirements "time: inject TimeProvider" | Uses `DateTime.Today`. Harmless here, but non-deterministic input | 0 |
| U6 | ⚪ low | [WeatherPageTests.cs](../../BlazorMAS.Tests/Components/Pages/WeatherPageTests.cs#L172) | csharp-conventions "no fire-and-forget" | `_ = …InvokeAsync(location)` in the helper. Deliberate and commented (it avoids a deadlock found during S09) | 0 |

Positive: hand-written fakes throughout, `NullLogger<T>`, `ThrowsExactly(Async)`, Arrange/Act/Assert, fresh `[TestInitialize]` state, real `MemoryCache` + `FakeTimeProvider` per S07 #6, and `[DynamicData]` boundary rows for EC-04a and the cloud classes. No `[Ignore]`, `.Result` or `.Wait()`. The suite is not happy-path-only, so the ≤4 cap doesn't apply.

Note: [full-unit-tester.md](../_work/reports/full-unit-tester.md) states that `WeatherPageTests.cs` was edited by the user after S09. U2 was already reported by the reviewer in R4, before Phase 5, so it is attributed to the unit-tester. `[ASK USER: did your edit touch the EC-03b assertions?]`

### Rationale
10 − 2 (U1) − 2 (U2) − 1 (U3) − 1 (U4) = **4**. The test names match all 21 IDs and every test is green. However, the written coverage rule for domain invariants is largely unmet, and one edge-case test asserts nothing meaningful for half of its claim.

## documenter-blazor — 9/10

### Completeness checklist

| Artefact | Expected location | Present | Notes |
|----------|-------------------|---------|-------|
| README.md | `docs/features/20261107-weather-forecast/` | ✅ | 93/150 lines; test totals 49/49 match Phase 5 |
| architecture.md | same | ✅ | 111/120 lines; Key Domain Entities table + 2 flow diagrams |
| decisions.md | same | ✅ | 62/200 lines; 1 entry each for plan approval, R1, R2, R3, R4, security, deferred skip; gate texts match run_log |
| requirements.md | same, `archived: true` | ✅ | Frontmatter prepended, `archived_date: 2026-11-09` |
| plan.md | same, `archived: true` | ✅ | Same |
| obstacles.md | only if a `fix:` cycle occurred | ✅ absent | No `fix:` gate (D9) |
| runbook.md | only if a real operational step exists | ✅ | Bootstrap Icons manual copy (R4-01 / plan Open Point 1) |
| ADR | `docs/adr/` only after confirmation | ✅ not created | `0001-ui-references-domain-directly` suggested, awaiting confirmation |
| `docs/_work/requirements.md`, `plan.md` | moved away | ✅ | Only orchestrator `reports/` and `slices/` remain |
| Templates | `docs/_templates/` | ✅ | Were missing; documenter created the 5 templates first, then copied from them |

### Findings

| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| D-1 | 🟡 medium | [architecture.md](../features/20261107-weather-forecast/architecture.md#L22-L34) | feature-documentation skill, Key Domain Entities ("file links", relative path depth) and "relative markdown links" | The 13 file paths are inline code spans, not clickable relative markdown links | −1 |
| D-2 | ⚪ low | [decisions.md](../features/20261107-weather-forecast/decisions.md#L56-L62) | Accuracy | The 2026-11-07 "Plan approved" entry also states completion and 49/49 results from 2026-11-09 (anachronistic mix of approval and outcome) | 0 |
| D-3 | ⚪ low | [README.md](../features/20261107-weather-forecast/README.md#L65) | Durability | Cites `docs/_work/reports/full-unit-tester.md`, a gitignored ephemeral path, as source | 0 |
| D-4 | ⚪ low | [architecture.md](../features/20261107-weather-forecast/architecture.md) Dependency Rules | Accuracy | States `UI → Application → Domain` but doesn't mention the direct UI → Domain usage (D1) that the documenter itself proposed as an ADR | 0 |

Confidentiality: no secrets, connection strings or report pastes found. DDD terms are used exactly.

### Rationale
10 − 1 (D-1) = **9**. Everything is in the right place, complete, traceable and within budget. Missing templates were handled by creating them, not by inventing structure ad hoc. Only the entity-table linking deviates from the skill.

## Recommendations

1. [.github/implementer-layers/infrastructure.md](../../.github/implementer-layers/infrastructure.md): add a checklist item "JSON response records: nullable reference fields are null-checked before passing to Domain ctors; string arrays are `string[]?` unless decisions say otherwise". This would have prevented both build-fixer runs.
2. [.github/agents/implementer-blazor.agent.md](../../.github/agents/implementer-blazor.agent.md): turn the reviewer's "complexity > 5" rule into an implementer rule (it currently states only "max 80 lines"). Suggest extracting validation helpers for response mapping.
3. [.github/agents/unit-tester-blazor.agent.md](../../.github/agents/unit-tester-blazor.agent.md): require one test per numbered slice decision that defines an exception or invariant (not only the named UC/EC tests), matching the "Domain: invariants and value-object validation" coverage rule.
4. [.github/skills/unit-testing/SKILL.md](../../.github/skills/unit-testing/SKILL.md): add a bUnit rule to assert on specific elements or `data-*`/CSS selectors instead of `Markup.Contains` with short numeric literals.
5. The planner's critical-code exception filters (`HttpRequestException or JsonException`) caused SEC-S02/S03 in two slices. Widen the shared pattern in the slice-verticals skill to include `NotSupportedException`/`InvalidOperationException` from `ReadFromJsonAsync`.
