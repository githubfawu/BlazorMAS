using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// Application service that loads the weather forecast for a selected location (UC-02).
/// </summary>
public interface IWeatherForecastService
{
    /// <summary>
    /// Loads the weather forecast for the selected location.
    /// </summary>
    /// <param name="location">The selected location; must not be <see langword="null"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The weather forecast with current conditions and five daily forecasts.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="location"/> is <see langword="null"/>.</exception>
    /// <exception cref="BlazorMAS.Domain.Exceptions.WeatherProviderUnavailableException">
    /// The provider cannot be reached, times out or returns an error (EC-02a).
    /// </exception>
    Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default);
}
