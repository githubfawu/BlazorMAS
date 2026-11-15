using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// Abstraction for a weather provider that fetches the <see cref="WeatherForecast"/> of a <see cref="Location"/>.
/// </summary>
public interface IWeatherForecastProvider
{
    /// <summary>
    /// Fetches the weather forecast for the given location.
    /// </summary>
    /// <param name="location">The location to fetch the forecast for; must not be <see langword="null"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The weather forecast for the location.</returns>
    /// <exception cref="BlazorMAS.Domain.Exceptions.WeatherProviderUnavailableException">
    /// The provider cannot be reached, times out or returns an error (EC-02a).
    /// </exception>
    Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken);
}
