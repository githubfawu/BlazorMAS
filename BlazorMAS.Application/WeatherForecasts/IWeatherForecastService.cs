using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

/// <summary>UC-02 ViewForecast.</summary>
public interface IWeatherForecastService
{
    /// <summary>Loads the WeatherForecast of the selected Location.</summary>
    /// <param name="location">The selected Location.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The WeatherForecast with current conditions and five daily forecasts.</returns>
    /// <exception cref="Domain.Exceptions.WeatherProviderUnavailableException">The provider is unavailable (EC-02a).</exception>
    Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default);
}
