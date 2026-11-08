✅ TESTS COMPLETE — S09-change-location
Test matrix coverage:
  UC-03: WeatherForecast_UC03_WhenLocationChanged_LoadsForecastOfNewLocation ✅
  EC-03a: WeatherForecast_EC03a_WhenSuperseded_DiscardsStaleResponse ✅
  EC-03b: WeatherForecast_EC03b_WhenLoadFails_ShowsErrorAndKeepsPreviousData ✅

Results: 3/3 passed  |  0 failed  |  0 skipped
Build: BlazorMAS.slnx 0 warnings, 0 errors.

Notes:
- New project BlazorMAS.Tests (MSTest 4.0.2 + bunit 2.14.0, EnableMSTestRunner, OutputType=Exe), added to BlazorMAS.slnx.
- bunit 2.0.66 pulled AngleSharp 1.3.0 (NU1902); bunit 2.14.0 resolves the warning.
- Run: dotnet test --project BlazorMAS.Tests/BlazorMAS.Tests.csproj
Ready for reviewer-blazor.
