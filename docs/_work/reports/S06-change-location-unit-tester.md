# S06-change-location — Unit-Tester-Report
plan_id: 20261125-weather-forecast | slice: S06 | date: 2026-11-25

✅ TESTS COMPLETE — S06-change-location

Test matrix coverage:
- UC-03: `WeatherCache_UC03_GetOrLoadAsync_WithCachedLocation_ReturnsCachedForecastWithoutSecondApiCall` ✅
  (zweiter Aufruf mit wertgleichem `Location` → genau 1 API-Call über `FakeWeatherApi.Calls`, identische Prognose)
- EC-02a: `WeatherCache_UC03_GetOrLoadAsync_AfterError_DoesNotCacheAndRetriesApi` ✅
  (1. Aufruf wirft `WeatherServiceException`, 2. Aufruf trifft die API erneut und liefert Erfolg)

Not tested by design (Decision 4): TTL-Ablauf (10 min) — kein `TimeProvider`, kein FakeTimeProvider-Einsatz.

Test file: `BlazorMAS.Tests/Services/WeatherCacheTests.cs` (new, 2 tests)
- Real `MemoryCache` (`new MemoryCache(new MemoryCacheOptions())`), hand-written `FakeWeatherApi` from S03 reused — no mock frameworks, no `HttpMessageHandler` stubs.
- No changes to existing tests or implementation required.

Regression (vollständig): `dotnet test BlazorMAS.Tests/BlazorMAS.Tests.csproj --nologo -v q --logger "console;verbosity=minimal"`

Results: 86/86 passed  |  0 failed  |  0 skipped  (84 bestehende + 2 neue)
Log: `TestResults/s06-regression.log`

Ready for reviewer-blazor.
