# S07-forecast-cache — Unit Tester Report

plan_id: 20261107-weather-forecast | slice_id: S07-forecast-cache | layer: Infrastructure

## Test matrix coverage

| ID | Aggregate | Scenario | Expected | Test Name | Status |
|----|-----------|----------|----------|-----------|--------|
| EC-02c | WeatherForecast | Same Location requested again within cache window | Served from cache, no provider call | `WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain` | ✅ |
| EC-02d | WeatherForecast | Cache entry older than the cache window | Data reloaded from provider | `WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain` | ✅ |

## Test file

`BlazorMAS.Infrastructure.Tests/WeatherForecasts/CachingWeatherForecastProviderTests.cs` (new)

- SUT: `CachingWeatherForecastProvider` (already implemented per slice decisions 2–4).
- Fakes (hand-written, no new NuGet packages — `Microsoft.Extensions.Caching.Memory` already referenced by Infrastructure):
  - `FakeWeatherForecastProvider : IWeatherForecastProvider` — counts calls, returns a fresh `WeatherForecast` per call via a factory (mirrors a real provider).
  - `FakeTimeProvider : TimeProvider` — settable `UtcNow` (decision 3: freshness via injected `TimeProvider`).
  - Real `MemoryCache(new MemoryCacheOptions())` (decision 6).
- EC-02c: first call loads (1 provider call), time advanced 5 min (< 10 min window), second call returns the same instance, provider still called once.
- EC-02d: first call loads, time advanced exactly `CacheDuration` (freshness check is strict `<`), second call reloads — provider called twice, distinct instances.

## Results

```
dotnet test BlazorMAS.Infrastructure.Tests/BlazorMAS.Infrastructure.Tests.csproj -- --output minimal
Total: 8 | Passed: 8 | Failed: 0 | Skipped: 0
```

(8 = 2 new S07 tests + 6 pre-existing OpenMeteo tests, all green.)

## Notes

- One fix iteration: initial EC-02d used a single shared forecast instance in the fake, so `AreNotSame` could not detect the reload; switched the fake to a per-call factory.
- No implementation changes were needed — `CachingWeatherForecastProvider` behaved per decisions 2–4.

Ready for reviewer-blazor.
