using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>
/// Application service for UC-02 ViewForecast.
/// </summary>
public interface IWeatherForecastService
{
    /// <summary>
    /// Views the weather forecast for the given location (UC-02): current conditions plus
    /// <see cref="WeatherForecast.DAY_COUNT"/> daily forecasts (today + next 4 days).
    /// </summary>
    /// <param name="location">The location selected by the user (UC-01).</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The <see cref="WeatherForecast"/> for the location.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="location"/> is null.</exception>
    /// <exception cref="WeatherProviderUnavailableException">
    /// The provider is unreachable, times out, or returns an invalid response (EC-02a).
    /// </exception>
    Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default);
}
