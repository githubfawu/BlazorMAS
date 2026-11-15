using System.Globalization;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.WeatherForecasts;

/// <summary>
/// Caching decorator for <see cref="IWeatherForecastProvider"/> that serves the
/// <see cref="WeatherForecast"/> of a <see cref="Location"/> from an in-memory cache
/// for <see cref="CacheDuration"/> (UC-02, EC-02c, EC-02d).
/// </summary>
public sealed class CachingWeatherForecastProvider(
    IWeatherForecastProvider inner, IMemoryCache memoryCache, TimeProvider timeProvider) : IWeatherForecastProvider
{
    private const string CacheKeyPrefix = "forecast:";

    /// <summary>The duration a forecast stays fresh in the cache (about 10 minutes).</summary>
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    /// <inheritdoc />
    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        var key = BuildCacheKey(location);
        var now = timeProvider.GetUtcNow();

        if (memoryCache.TryGetValue(key, out CachedForecast? cached) && now - cached!.LoadedAt < CacheDuration)
        {
            return cached.WeatherForecast;
        }

        var forecast = await inner.GetWeatherForecastAsync(location, cancellationToken);
        memoryCache.Set(key, new CachedForecast(forecast, now), CacheDuration);
        return forecast;
    }

    private static string BuildCacheKey(Location location)
    {
        // SECURITY: review required — cache key is derived from user-supplied coordinates.
        var latitude = location.Latitude.ToString("F4", CultureInfo.InvariantCulture);
        var longitude = location.Longitude.ToString("F4", CultureInfo.InvariantCulture);
        return $"{CacheKeyPrefix}{latitude}:{longitude}";
    }

    private sealed record CachedForecast(WeatherForecast WeatherForecast, DateTimeOffset LoadedAt);
}
