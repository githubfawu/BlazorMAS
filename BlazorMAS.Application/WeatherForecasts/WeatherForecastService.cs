using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// Use case UC-02: view the weather forecast for a selected location.
/// Validates the location and delegates the lookup to the
/// <see cref="IWeatherForecastProvider"/>.
/// </summary>
public sealed class WeatherForecastService(IWeatherForecastProvider forecastProvider, ILogger<WeatherForecastService> logger) : IWeatherForecastService
{
    /// <inheritdoc />
    public async Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);

        // Decision 5: provider exceptions (incl. WeatherProviderUnavailableException, EC-02a)
        // are not caught here.
        var forecast = await forecastProvider.GetWeatherForecastAsync(location, cancellationToken);

        logger.LogInformation(
            "Weather forecast for {LocationName} loaded with {DayCount} daily forecast(s).",
            location.Name,
            forecast.DailyForecasts.Count);

        return forecast;
    }
}
