using System.Net;
using System.Text;
using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.OpenMeteo;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

[TestClass]
public sealed class OpenMeteoWeatherForecastProviderTests
{
    private readonly ILogger<OpenMeteoWeatherForecastProvider> _logger = NullLogger<OpenMeteoWeatherForecastProvider>.Instance;

    [TestMethod]
    public async Task WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts()
    {
        // Arrange
        var json = """
            {
                "daily": {
                    "time": ["2024-01-01", "2024-01-02", "2024-01-03", "2024-01-04", "2024-01-05"],
                    "temperature_2m_min": [10, 12, 8, 15, 11],
                    "temperature_2m_max": [18, 22, 16, 25, 20],
                    "cloud_cover_mean": [40, 60, 30, 70, 50],
                    "wind_speed_10m_max": [15, 20, 10, 25, 18],
                    "wind_gusts_10m_max": [25, 30, 15, 35, 25],
                    "uv_index_max": [3, 5, 2, 7, 4]
                },
                "current": {
                    "temperature_2m": 15.5
                }
            }
            """;

        var handler = new FakeHttpMessageHandler(json);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS)
        };
        var provider = new OpenMeteoWeatherForecastProvider(httpClient, _logger);

        var location = new Location(
            "Berlin",
            "Berlin",
            "Germany",
            52.52,
            13.40,
            "Europe/Berlin"
        );

        // Act
        var result = await provider.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(5, result.DailyForecasts.Count);
        Assert.AreEqual(15.5, result.CurrentConditions.Temperature.Celsius);
    }

    [TestMethod]
    public async Task WeatherForecast_UC02_Today_IncludesCurrentTemperatureInCelsius()
    {
        // Arrange
        var json = """
            {
                "daily": {
                    "time": ["2024-01-01", "2024-01-02", "2024-01-03", "2024-01-04", "2024-01-05"],
                    "temperature_2m_min": [10, 12, 8, 15, 11],
                    "temperature_2m_max": [18, 22, 16, 25, 20],
                    "cloud_cover_mean": [40, 60, 30, 70, 50],
                    "wind_speed_10m_max": [15, 20, 10, 25, 18],
                    "wind_gusts_10m_max": [25, 30, 15, 35, 25],
                    "uv_index_max": [3, 5, 2, 7, 4]
                },
                "current": {
                    "temperature_2m": 18.2
                }
            }
            """;

        var handler = new FakeHttpMessageHandler(json);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS)
        };
        var provider = new OpenMeteoWeatherForecastProvider(httpClient, _logger);

        var location = new Location(
            "Berlin",
            "Berlin",
            "Germany",
            52.52,
            13.40,
            "Europe/Berlin"
        );

        // Act
        var result = await provider.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(18.2, result.CurrentConditions.Temperature.Celsius);
    }

    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        var handler = new FakeHttpMessageHandler(HttpStatusCode.InternalServerError);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS)
        };
        var provider = new OpenMeteoWeatherForecastProvider(httpClient, _logger);

        var location = new Location(
            "Berlin",
            "Berlin",
            "Germany",
            52.52,
            13.40,
            "Europe/Berlin"
        );

        // Act & Assert
        await Assert.ThrowsExceptionAsync<WeatherProviderUnavailableException>(
            () => provider.GetWeatherForecastAsync(location, CancellationToken.None));
    }
}