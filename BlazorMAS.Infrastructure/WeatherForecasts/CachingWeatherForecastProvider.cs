using System.Globalization;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.WeatherForecasts;

/// <summary>
/// Decorator around <see cref="IWeatherForecastProvider"/> serving cached forecasts per
/// location for <see cref="CacheDuration"/> (UC-02, EC-02c / EC-02d). The Application
/// layer is unaware of caching (decision 1).
/// </summary>
public sealed class CachingWeatherForecastProvider(
    IWeatherForecastProvider inner, IMemoryCache memoryCache, TimeProvider timeProvider) : IWeatherForecastProvider
{
    /// <summary>How long a forecast for one location stays fresh (UC-02, about 10 minutes).</summary>
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    /// <inheritdoc />
    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        // SECURITY: review required — the cache key is built from the validated coordinates (decision 2).
        var key = string.Create(CultureInfo.InvariantCulture, $"forecast:{location.Latitude:F4}:{location.Longitude:F4}");

        // EC-02c: a fresh entry is served from the cache without calling the provider.
        // EC-02d: freshness is decided via the injected TimeProvider, not the MemoryCache clock (decision 3).
        var now = timeProvider.GetUtcNow();
        if (memoryCache.TryGetValue(key, out CachedForecast? cached) && now - cached!.LoadedAt < CacheDuration)
        {
            return cached.WeatherForecast;
        }

        // Decision 4: exceptions (incl. WeatherProviderUnavailableException, cancellation) are
        // never cached and propagate unchanged — the cache.Set below is only reached on success.
        var forecast = await inner.GetWeatherForecastAsync(location, cancellationToken);
        memoryCache.Set(key, new CachedForecast(forecast, now), CacheDuration);
        return forecast;
    }

    private sealed record CachedForecast(WeatherForecast WeatherForecast, DateTimeOffset LoadedAt);
}
