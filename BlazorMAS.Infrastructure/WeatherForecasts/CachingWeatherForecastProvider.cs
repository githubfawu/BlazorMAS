using System.Globalization;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.WeatherForecasts;

/// <summary>
/// Caching decorator around an <see cref="IWeatherForecastProvider"/> (UC-02, EC-02c/EC-02d):
/// forecasts are cached per location for <see cref="CacheDuration"/>. Freshness is decided
/// via the injected <see cref="TimeProvider"/> (decision 3); exceptions are never cached
/// and propagate unchanged (decision 4).
/// </summary>
public sealed class CachingWeatherForecastProvider(
    IWeatherForecastProvider inner, IMemoryCache memoryCache, TimeProvider timeProvider) : IWeatherForecastProvider
{
    /// <summary>Cache window per location (decision 2).</summary>
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    /// <inheritdoc />
    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        // SECURITY: review required — cache key built from validated coordinates
        var key = string.Create(CultureInfo.InvariantCulture, $"forecast:{location.Latitude:F4}:{location.Longitude:F4}");
        var now = timeProvider.GetUtcNow();
        if (memoryCache.TryGetValue(key, out CachedForecast? cached) && now - cached!.LoadedAt < CacheDuration)
        {
            return cached.WeatherForecast;
        }

        var forecast = await inner.GetWeatherForecastAsync(location, cancellationToken);
        memoryCache.Set(key, new CachedForecast(forecast, now), CacheDuration);
        return forecast;
    }

    private sealed record CachedForecast(WeatherForecast WeatherForecast, DateTimeOffset LoadedAt);
}
