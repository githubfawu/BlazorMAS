using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// Abstraction over the external weather data provider (Open-Meteo) for UC-02 ViewForecast.
/// Implemented in the Infrastructure layer.
/// </summary>
public interface IWeatherForecastProvider
{
    /// <summary>
    /// Loads the weather forecast for the given location: current conditions plus
    /// <see cref="WeatherForecast.DAY_COUNT"/> daily forecasts (UC-02).
    /// </summary>
    /// <param name="location">The selected location to get the forecast for.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The validated <see cref="WeatherForecast"/> for the location.</returns>
    /// <exception cref="WeatherProviderUnavailableException">
    /// The provider is unreachable, times out, or returns an invalid response (EC-02a).
    /// </exception>
    Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken);
}
