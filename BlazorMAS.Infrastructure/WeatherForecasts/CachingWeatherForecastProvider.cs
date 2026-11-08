using System.Globalization;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Infrastructure.WeatherForecasts;

public sealed class CachingWeatherForecastProvider(
    IWeatherForecastProvider inner, IMemoryCache memoryCache, TimeProvider timeProvider) : IWeatherForecastProvider
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public async Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken)
    {
        if (location == null)
            throw new ArgumentNullException(nameof(location));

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

    public record CachedForecast(WeatherForecast WeatherForecast, DateTimeOffset LoadedAt);
}