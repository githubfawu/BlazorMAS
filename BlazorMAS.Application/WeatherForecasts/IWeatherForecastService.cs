using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// Use case UC-02: view the weather forecast for a selected location.
/// </summary>
public interface IWeatherForecastService
{
    /// <summary>
    /// Views the <see cref="WeatherForecast"/> for the given location.
    /// </summary>
    /// <param name="location">The location to view the forecast for.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <exception cref="ArgumentNullException"><paramref name="location"/> is <c>null</c>.</exception>
    /// <exception cref="BlazorMAS.Domain.Exceptions.WeatherProviderUnavailableException">
    /// The provider cannot be reached, times out or returns an error (EC-02a).
    /// </exception>
    Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default);
}
