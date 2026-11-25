# 📋 REVIEW REPORT — R1 (S00-setup, S01-wx-model, S02-search-location)
Reviewer: reviewer-blazor (AI-generated report)
Plan: 20261125-weather-forecast

## Summary
Issues found: 11 (🔴 0 critical / 🟠 3 high / 🟡 6 medium / 🟢 2 low)
Verdict: No critical issues. All UC/EC IDs in this batch have tests. 3 high-complexity issues are listed under "Fix now". A human must approve.

## Layer Separation
PASS (within Decision D1)
- Weather/ (domain) only references System. No EF, ASP.NET or Blazor.
- Services/IGeocodingService and LocationSearchService (application) only reference BlazorMAS.Weather.
- GeocodingService (infrastructure) → LocationSearchService.MAX_RESULTS is an outer→inner reference, which is allowed.
- LocationSearch.razor only injects LocationSearchService. No HttpClient or GeocodingService is injected directly.
- Program.cs registers DI only, as specified in S02 decision 4.
- Using the Location type in the component is allowed because the slice skeleton's EventCallback<Location> requires it.

## DDD Naming Consistency
PASS
- Location, WeatherCondition and WeatherServiceException match the glossary context lines exactly.
- UC-01 SearchLocation is implemented as LocationSearchService.SearchAsync and the LocationSearch component, as fixed in the S02 skeleton.
- Note: the S01 slice still names open-meteo/icons. The code uses Templarian/MaterialDesign per human decision B1. This is documented in WeatherCondition.cs:176-184 and is not an issue.

## Clean Code / SOLID / KISS
- LocationSearch.razor:70 OnInputAsync — cyclomatic complexity ≈ 8. Debounce, length check, two catch paths and stale-response checks are all in one method. → R1-01
- LocationSearch.razor:114 OnKeyDownAsync — complexity ≈ 8 (4 cases + 3 when-guards + &&). → R1-02
- GeocodingService.cs MapResults — complexity 6 (if + foreach + if with 2 × ||). → R1-03
- The SymbolPath and Description switch expressions in WeatherCondition.cs are flat lookup tables. They are deliberately not flagged for complexity.
- GeocodingService.cs:31 — the API base URL and language=de are hardcoded inline. → R1-06
- WeatherCondition.cs:137 — the `Unknown =>` arm is redundant next to `_ =>`. → R1-10
- Location.cs:21 — typo "Gebreitung". → R1-11
- LocationSearch.razor:128 — Escape clears the list but doesn't cancel a pending debounce/search, so the list comes back about 300 ms later. → R1-05
- WeatherCondition.cs SymbolPath — mixed return type: a CDN-relative file name, or an app-absolute path for Unknown. The consumer in S05 must handle both. → R1-07

## Test Coverage (UC/EC IDs)
| ID | Test Name | Status |
|----|-----------|--------|
| UC-01 | Location_UC01_SearchLocation_WithValidName_ReturnsCandidateList | ✅ Found (Trim + MAX_RESULTS + order) |
| EC-01a | Location_EC01a_WhenQueryTooShort_GeocodingFakeIsNotCalled (5 DataRows) | ✅ Found (null/""/blanks/" B"/"1", no fake call) |
| WMO | WeatherCondition_UC02_FromWmoCode_WithKnownCode_ReturnsMappedCondition | ✅ Found (all 28 codes) |
| WMO | WeatherCondition_EC02b_FromWmoCode_WithUnknownCode_ReturnsUnknown | ✅ Found |
| WMO | WeatherCondition_UC02_SymbolPath_* / _Description_* (+ EC02b Unknown) | ✅ Found |
| D4 | Location_UC01_Equals_WithIdenticalValues/DifferentPostalCode | ✅ Found |
- No .Result or .Wait() calls. Uses a hand-written fake (FakeGeocodingService), with no real HTTP or DB.
- Gap (not mandated by the slice): GeocodingService has no tests. URL encoding (security-sensitive), the split between timeout and caller cancellation, and missing-field → WeatherServiceException are all unverified. → R1-04
- S00: the csproj targets net10.0 and uses only Microsoft.*/MSTest.* packages, matching the policy. The ProjectReference and the slnx entry are present. PASS.

## OWASP Basics
- A03 Injection (S02 security-sensitive): PASS. Free text only reaches the URL through Uri.EscapeDataString (GeocodingService.cs:31). The host and path are constant, so the user can't change the target (no SSRF). The input is trimmed and checked for minimum length before the call.
- A09: PASS for sensitive data, because the search term isn't logged. However, search failures are swallowed in LocationSearch.razor without any log entry. → R1-08
- A08 Integrity: WeatherIcons.BASE_URL uses `@latest`. That's an unpinned third-party CDN, so its content can change without notice. → R1-09
- A02: PASS. Exception messages aren't rendered to the UI; only a generic notice is shown.
- A01: No pages or endpoints in this batch need auth (anonymous public app).
- weather-unknown.svg: no script or external reference.

## Issues List
### Fix now (🔴 critical / 🟠 high)
R1-01 | 🟠 | S02 | ui | BlazorMAS/Components/Weather/LocationSearch.razor:70 | OnInputAsync complexity ≈ 8 | Extract `private bool TryHandleTooShortInput(string value)` (Trim/MIN_LENGTH/_notice) and `private async Task RunDebouncedSearchAsync(string value, CancellationTokenSource cts)` (Delay + SearchAsync + stale check + catch blocks)
R1-02 | 🟠 | S02 | ui | BlazorMAS/Components/Weather/LocationSearch.razor:114 | OnKeyDownAsync complexity ≈ 8 | Move ArrowDown/ArrowUp into `private void MoveActiveIndex(int delta)` (modulo wrap) and keep only one call per case in the switch
R1-03 | 🟠 | S02 | infrastructure | BlazorMAS/Services/GeocodingService.cs (MapResults) | complexity 6 | Extract `private static Location ToLocation(GeocodingResult r)` (null-check + throw + mapping); MapResults then becomes `payload?.Results is { Count: > 0 } r ? r.Select(ToLocation).ToList() : []`

### Deferred to Phase 5 (🟡 medium / 🟢 low)
R1-04 | 🟡 | S02 | tests | BlazorMAS.Tests/Services/ (new GeocodingServiceTests.cs) | Security-sensitive URL building and error mapping are untested | Use a fake HttpMessageHandler + IHttpClientFactory fake: assert the request URI contains `name=K%C3%B6ln%20%26x` for input "Köln &x"; HttpRequestException → WeatherServiceException; timeout → WeatherServiceException; external ct → OperationCanceledException
R1-05 | 🟡 | S02 | ui | BlazorMAS/Components/Weather/LocationSearch.razor:128 | Escape doesn't cancel the pending search, so the list reappears | In `case "Escape":` also call `_debounceCts?.Cancel();`
R1-06 | 🟡 | S02 | infrastructure | BlazorMAS/Services/GeocodingService.cs:31 | Magic strings (base URL, language) | `private const string SEARCH_URL = "https://geocoding-api.open-meteo.com/v1/search";` and `private const string LANGUAGE = "de";`, then interpolate them
R1-07 | 🟡 | S01 | domain | BlazorMAS/Weather/WeatherCondition.cs:118 | SymbolPath returns either a CDN-relative or an app-absolute path | Add `public static string SymbolUrl(this WeatherCondition c) => c == WeatherCondition.Unknown ? FALLBACK_ICON_PATH : WeatherIcons.BASE_URL + c.SymbolPath();` for S05 to use
R1-08 | 🟡 | S02 | ui | BlazorMAS/Components/Weather/LocationSearch.razor (catch WeatherServiceException) | Failure isn't logged (A09) | `@inject ILogger<LocationSearch> Logger` + `Logger.LogWarning(ex, "Location search failed");` (without the search term)
R1-09 | 🟡 | S01 | domain | BlazorMAS/Weather/WeatherCondition.cs:185 | `@latest` = unpinned CDN content (A08) | Pin to a fixed release tag of Templarian/MaterialDesign (check the exact tag in the repo), e.g. `...MaterialDesign@<tag>/svg/`
R1-10 | 🟢 | S01 | domain | BlazorMAS/Weather/WeatherCondition.cs:137 | Redundant switch arm | Remove the line `WeatherCondition.Unknown => FALLBACK_ICON_PATH,` (`_ =>` already covers it)
R1-11 | 🟢 | S01 | domain | BlazorMAS/Weather/Location.cs:21 | Typo in XML doc | Change "Gebreitung" to "Breitengrad"

---
⚠️  STATUS: PENDING HUMAN APPROVAL
→ This report was generated by AI. AI cannot approve its own output.
→ Type "ok" to accept the batch (deferred issues are collected for Phase 5).
→ Type "fix" to fix all "Fix now" issues, or "fix: {ids or description}" for a selection.
