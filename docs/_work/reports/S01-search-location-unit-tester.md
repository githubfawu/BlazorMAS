# S01-search-location — Unit Tester Report

plan_id: 20261107-weather-forecast | slice_id: S01-search-location | layer: Application

## Test matrix coverage
| ID | Aggregate | Scenario | Expected | Test Name | Status |
|----|-----------|----------|----------|-----------|--------|
| UC-01 | Location | SearchLocation with a place name | Returns matching locations | `LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations` | ✅ |
| UC-01 | Location | SearchLocation with a postal code | Returns matching locations | `LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations` | ✅ |
| EC-01a | Location | Query shorter than 2 chars | No provider call, empty result | `LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall` | ✅ |
| EC-01b | Location | Provider returns no match | Empty result | `LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult` | ✅ |

## Results
- Total: 4 | Passed: 4 | Failed: 0 | Skipped: 0
- Runner: Microsoft.Testing.Platform (per `global.json`)
- Command: `dotnet test --project BlazorMAS.Application.Tests\BlazorMAS.Application.Tests.csproj`

## Notes
- Created `BlazorMAS.Application.Tests` (MSTest) and added it to `BlazorMAS.slnx`.
- The project uses the `MSTest.Sdk` outer SDK (`<Project Sdk="MSTest.Sdk">`), which sets
  `IsTestingPlatformApplication=true` so `dotnet test` classifies it as an MTP project (required
  by the `global.json` runner). `MSTest.Sdk` version `4.5.3` is pinned in `global.json` under
  `msbuild-sdks`.
- `MSTest.Sdk` auto-references `MSTest.TestFramework`, `MSTest.TestAdapter`,
  `Microsoft.Testing.Platform` and the default MTP extensions (TrxReport, CodeCoverage, HangDump,
  CrashDump).
- `FakeLocationProvider` (hand-written, in the test file) counts calls and records the last query;
  `NullLogger<LocationSearchService>.Instance` is used for the logger.
- No implementation changes were required — all tests passed against the existing source.

Ready for reviewer-blazor.
