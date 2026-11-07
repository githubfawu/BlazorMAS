using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Logging;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// UC-02 ViewForecast: loads the weather forecast for a selected location by delegating
/// to the <see cref="IWeatherForecastProvider"/> (decision 5). Caching is added in S07.
/// </summary>
/// <remarks>
/// Provider exceptions, including <see cref="WeatherProviderUnavailableException"/> (EC-02a)
/// and <see cref="OperationCanceledException"/>, are not caught here — the UI renders the
/// German error message in S08. Only the location name is logged, never coordinates.
/// </remarks>
public sealed class WeatherForecastService(IWeatherForecastProvider forecastProvider, ILogger<WeatherForecastService> logger)
    : IWeatherForecastService
{
    /// <summary>
    /// Views the weather forecast for the given location (UC-02).
    /// A null location throws <see cref="ArgumentNullException"/> (decision 5); an unreachable
    /// provider surfaces as <see cref="WeatherProviderUnavailableException"/> (EC-02a).
    /// </summary>
    public async Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);

        var forecast = await forecastProvider.GetWeatherForecastAsync(location, cancellationToken);

        logger.LogInformation(
            "ViewForecast loaded for location {LocationName}: {DayCount} daily forecasts.",
            location.Name,
            forecast.DailyForecasts.Count);

        return forecast;
    }
}
