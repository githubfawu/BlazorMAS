# S07-forecast-cache — UC-02 ViewForecast (server-side cache)
plan_id: 20261107-weather-forecast | wave: 6 | review batch: R3 | depends on: S06-forecast-provider | security-sensitive: yes — cache key built from validated coordinates
context: UC-02 | EC-02c, EC-02d | WeatherForecast, Location | tests: EC-02c, EC-02d
skeleton: 710 chars | critical: 560 chars | TODOs: 1

<!-- context:begin -->
### Use case
### UC-02: ViewForecast
- **Actor:** Anonymous User
- **Precondition:** User has selected a Location (UC-01)
- **Steps:**
  1. System loads the WeatherForecast for the Location (server-side cache, about 10 minutes per Location)
  2. System shows for today: current temperature in °C plus min/max, cloud cover icon with label, wind peak and gust peak in km/h, UV index with sunscreen recommendation
  3. System shows the next 4 days in the same form, except that no current temperature is shown (min/max only)
- **Success:** 5 day cards (today + 4) are visible with all values; days are calendar days in the Location's time zone

### Edge cases
| ID | Use Case | Condition | Expected Result |
|----|----------|-----------|-----------------|
| EC-02c | UC-02 | Same Location requested again within cache window | Served from cache, no provider call |
| EC-02d | UC-02 | Cache entry older than the cache window | Data reloaded from provider |

### Glossary
| Term | Meaning in this system | DDD Type |
|------|------------------------|----------|
| Location | Selectable place (name, region, country, latitude, longitude, time zone) found by place name or postal code | Value Object |
| WeatherForecast | Weather data of one Location: current conditions plus 5 daily forecasts (today + next 4 days) | Aggregate Root |

### Tests
- `WeatherForecast_EC02c_WhenCachedForLocation_DoesNotCallProviderAgain`
- `WeatherForecast_EC02d_WhenCacheExpired_LoadsFromProviderAgain`
<!-- context:end -->

## Scope
UC-02 part 4 of 4: decorator around `OpenMeteoWeatherForecastProvider` with `IMemoryCache`.

## Decisions
1. Decorator pattern in Infrastructure; the Application layer is unaware of caching.
2. Cache key = coordinates only, 4 decimals, invariant culture (critical code); `Location` already validated the ranges (S01).
3. Freshness is decided via injected `TimeProvider` (stored `LoadedAt`), not the `MemoryCache` clock — makes EC-02d testable. The `MemoryCache` expiration is only for memory cleanup.
4. Exceptions (incl. `WeatherProviderUnavailableException`, cancellation) are never cached and propagate unchanged.
5. DI: the block below **replaces** the `AddTransient<IWeatherForecastProvider>` line from S06.
6. Tests: real `MemoryCache(new MemoryCacheOptions())`, hand-written `FakeTimeProvider : TimeProvider` (settable `GetUtcNow`) and `FakeWeatherForecastProvider` counting calls.

## Files per Layer
- domain: none
- application: none
- infrastructure: `BlazorMAS.Infrastructure/WeatherForecasts/CachingWeatherForecastProvider.cs` (new), `BlazorMAS.Infrastructure/DependencyInjection.cs` (change: decorator wiring) | migration: none
- ui: none
- tests: `BlazorMAS.Infrastructure.Tests/WeatherForecasts/CachingWeatherForecastProviderTests.cs` (new)

## Reference
- domain: none | application: none | infrastructure: `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs` | ui: none | tests: `BlazorMAS.Infrastructure.Tests/OpenMeteo/OpenMeteoWeatherForecastProviderTests.cs`

## Uses
- S01: `BlazorMAS.Domain/Locations/Location.cs` (Location)
- S05: `BlazorMAS.Domain/WeatherForecasts/WeatherForecast.cs` (WeatherForecast)
- S06: `BlazorMAS.Application/WeatherForecasts/IWeatherForecastProvider.cs` (IWeatherForecastProvider), `BlazorMAS.Infrastructure/OpenMeteo/OpenMeteoWeatherForecastProvider.cs` (OpenMeteoWeatherForecastProvider), `BlazorMAS.Infrastructure/DependencyInjection.cs` (AddInfrastructure)

## Skeleton (contracts only)
### `BlazorMAS.Infrastructure/WeatherForecasts/CachingWeatherForecastProvider.cs` (infrastructure)
```csharp
namespace BlazorMAS.Infrastructure.WeatherForecasts;

public sealed class CachingWeatherForecastProvider(
    IWeatherForecastProvider inner, IMemoryCache memoryCache, TimeProvider timeProvider) : IWeatherForecastProvider
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
        => throw new NotImplementedException(); // TODO: EC-02c, EC-02d; decisions 2-4
}
```

### `BlazorMAS.Infrastructure/DependencyInjection.cs` (infrastructure, inside `AddInfrastructure`)
```csharp
services.AddMemoryCache();
services.TryAddSingleton(TimeProvider.System);
services.AddTransient<IWeatherForecastProvider>(sp => new CachingWeatherForecastProvider(
    sp.GetRequiredService<OpenMeteoWeatherForecastProvider>(),
    sp.GetRequiredService<IMemoryCache>(),
    sp.GetRequiredService<TimeProvider>()));
```

## Critical code
### `CachingWeatherForecastProvider.GetWeatherForecastAsync` — key and freshness
```csharp
var key = string.Create(CultureInfo.InvariantCulture, $"forecast:{location.Latitude:F4}:{location.Longitude:F4}");
var now = timeProvider.GetUtcNow();
if (memoryCache.TryGetValue(key, out CachedForecast? cached) && now - cached!.LoadedAt < CacheDuration)
{
    return cached.WeatherForecast;
}
var forecast = await inner.GetWeatherForecastAsync(location, cancellationToken);
memoryCache.Set(key, new CachedForecast(forecast, now), CacheDuration);
return forecast;
// private sealed record CachedForecast(WeatherForecast WeatherForecast, DateTimeOffset LoadedAt);
```
