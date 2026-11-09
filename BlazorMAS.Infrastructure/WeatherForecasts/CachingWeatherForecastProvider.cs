using System.Globalization;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.WeatherForecasts;

public sealed class CachingWeatherForecastProvider(
    IWeatherForecastProvider inner,
    IMemoryCache memoryCache,
    TimeProvider timeProvider) : IWeatherForecastProvider
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(location);

        var key = string.Format(CultureInfo.InvariantCulture, "forecast:{0}:{1}",
            location.Latitude.ToString("F4", CultureInfo.InvariantCulture),
            location.Longitude.ToString("F4", CultureInfo.InvariantCulture));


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