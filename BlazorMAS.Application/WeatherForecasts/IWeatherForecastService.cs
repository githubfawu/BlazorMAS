using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

public interface IWeatherForecastService
{
    Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default);
}