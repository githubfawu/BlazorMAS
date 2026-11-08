using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>Implements UC-02 ViewForecast on top of <see cref="IWeatherForecastProvider"/>.</summary>
public sealed class WeatherForecastService(
    IWeatherForecastProvider weatherForecastProvider,
    ILogger<WeatherForecastService> logger) : IWeatherForecastService
{
    /// <inheritdoc />
    public async Task<WeatherForecast> ViewForecastAsync(
        Location location,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);

        var forecast = await weatherForecastProvider.GetWeatherForecastAsync(location, cancellationToken);
        logger.LogInformation("Weather forecast loaded");
        return forecast;
    }
}
