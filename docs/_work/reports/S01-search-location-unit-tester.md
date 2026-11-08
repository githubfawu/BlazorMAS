✅ TESTS COMPLETE — S01-search-location
Test matrix coverage:
  UC-01: LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations ✅
  UC-01: LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations ✅
  EC-01a: LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall ✅ (5 DataRows: null, "", "  ", "B", " B ")
  EC-01b: LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult ✅

Results: 8/8 passed  |  0 failed  |  0 skipped
Notes: created BlazorMAS.Application.Tests (MSTest 4.0.2, `EnableMSTestRunner` + `OutputType=Exe` because global.json requires Microsoft.Testing.Platform), added to BlazorMAS.slnx. Run with `dotnet test --project BlazorMAS.Application.Tests\BlazorMAS.Application.Tests.csproj`.
Ready for reviewer-blazor.
