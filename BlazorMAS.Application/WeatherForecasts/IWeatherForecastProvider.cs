using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>Loads WeatherForecasts from an external provider.</summary>
public interface IWeatherForecastProvider
{
    /// <summary>Loads the WeatherForecast of a Location.</summary>
    /// <param name="location">The selected Location.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The WeatherForecast of the Location.</returns>
    /// <exception cref="Domain.Exceptions.WeatherProviderUnavailableException">The provider is unreachable, times out or returns an error.</exception>
    Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken);
}
