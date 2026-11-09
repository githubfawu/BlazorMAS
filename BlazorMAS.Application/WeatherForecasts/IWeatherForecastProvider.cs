using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Application.WeatherForecasts;

public interface IWeatherForecastProvider
{
    Task<WeatherForecast> GetWeatherForecastAsync(Location location, CancellationToken cancellationToken);
}