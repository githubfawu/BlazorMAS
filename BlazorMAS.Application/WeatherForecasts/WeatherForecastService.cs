using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.WeatherForecasts;

public sealed class WeatherForecastService(
    IWeatherForecastProvider weatherForecastProvider)
    : IWeatherForecastService
{
    public async Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);

        return await weatherForecastProvider.GetWeatherForecastAsync(location, cancellationToken);
    }
}