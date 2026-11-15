using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// Loads the weather forecast for a selected location (UC-02).
/// </summary>
public sealed class WeatherForecastService(
    IWeatherForecastProvider forecastProvider,
    ILogger<WeatherForecastService> logger) : IWeatherForecastService
{
    /// <inheritdoc />
    public async Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);

        var forecast = await forecastProvider.GetWeatherForecastAsync(location, cancellationToken);

        logger.LogInformation(
            "Weather forecast loaded: {DailyForecastCount} daily forecast(s).",
            forecast.DailyForecasts.Count);

        return forecast;
    }
}
