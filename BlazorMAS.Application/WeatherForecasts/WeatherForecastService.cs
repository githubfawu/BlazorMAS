using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace BlazorMAS.Application.WeatherForecasts;

public sealed class WeatherForecastService(IWeatherForecastProvider weatherForecastProvider, ILogger<WeatherForecastService> logger) : IWeatherForecastService
{
    public async Task<WeatherForecast> ViewForecastAsync(Location location, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(location);
        
        try
        {
            var weatherForecast = await weatherForecastProvider.GetWeatherForecastAsync(location, cancellationToken);
            logger.LogInformation("Weather forecast retrieved for location {LocationName}", location.Name);
            return weatherForecast;
        }
        catch (Exception ex) when (ex is WeatherProviderUnavailableException or HttpRequestException or JsonException)
        {
            logger.LogError(ex, "Failed to retrieve weather forecast for location {LocationName}", location.Name);
            throw;
        }
    }
}