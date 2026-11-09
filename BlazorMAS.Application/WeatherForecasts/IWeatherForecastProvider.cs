using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// Abstraction over the external weather forecast provider (UC-02).
/// Implemented in the Infrastructure layer.
/// </summary>
public interface IWeatherForecastProvider
{
    /// <summary>
    /// Loads the <see cref="WeatherForecast"/> for the given location.
    /// </summary>
    /// <param name="location">The location to load the forecast for.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <exception cref="BlazorMAS.Domain.Exceptions.WeatherProviderUnavailableException">
    /// The provider cannot be reached, times out or returns an error (EC-02a).
    /// </exception>
    Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken);
}
