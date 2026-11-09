using BlazorMAS.Application.WeatherForecasts;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.OpenMeteo;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

[TestClass]
[DoNotParallelize]
public sealed class OpenMeteoWeatherForecastProviderTests
{
    private FakeHttpMessageHandler _fakeHttpHandler = null!;
    private HttpClient _httpClient = null!;
    private ILogger<OpenMeteoWeatherForecastProvider> _logger = null!;
    private OpenMeteoWeatherForecastProvider _provider = null!;

    [TestInitialize]
    public void Setup()
    {
        _fakeHttpHandler = new FakeHttpMessageHandler();
        _httpClient = new HttpClient(_fakeHttpHandler);
        _httpClient.BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS);
        _httpClient.Timeout = OpenMeteoWeatherForecastProvider.Timeout;
        _logger = NullLogger<OpenMeteoWeatherForecastProvider>.Instance;
        _provider = new OpenMeteoWeatherForecastProvider(_httpClient, _logger);
    }

    [TestMethod]
    public async Task WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts()
    {
        // Arrange
        var location = new Location("TestLocation", "TestRegion", "TestCountry", 52.5200, 13.4050, "Europe/Berlin");
        var jsonResponse = "{\"current\":{\"temperature_2m\":20.5},\"daily\":{\"time\":[\"2026-11-09\",\"2026-11-10\",\"2026-11-11\",\"2026-11-12\",\"2026-11-13\"],\"temperature_2m_max\":[22.0,23.0,24.0,25.0,26.0],\"temperature_2m_min\":[18.0,19.0,20.0,21.0,22.0],\"cloud_cover_mean\":[50.0,60.0,70.0,80.0,90.0],\"wind_speed_10m_max\":[15.0,16.0,17.0,18.0,19.0],\"wind_gusts_10m_max\":[20.0,21.0,22.0,23.0,24.0],\"uv_index_max\":[5.0,6.0,7.0,8.0,9.0]}}";
        _fakeHttpHandler.StatusCode = HttpStatusCode.OK;
        _fakeHttpHandler.ResponseContent = jsonResponse;

        // Act
        var result = await _provider.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.CurrentConditions);
        Assert.IsNotNull(result.DailyForecasts);
        Assert.HasCount(5, result.DailyForecasts);
    }

    [TestMethod]
    public async Task WeatherForecast_UC02_Today_IncludesCurrentTemperatureInCelsius()
    {
        // Arrange
        var location = new Location("TestLocation", "TestRegion", "TestCountry", 52.5200, 13.4050, "Europe/Berlin");
        var jsonResponse = "{\"current\":{\"temperature_2m\":20.5},\"daily\":{\"time\":[\"2026-11-09\",\"2026-11-10\",\"2026-11-11\",\"2026-11-12\",\"2026-11-13\"],\"temperature_2m_max\":[22.0,23.0,24.0,25.0,26.0],\"temperature_2m_min\":[18.0,19.0,20.0,21.0,22.0],\"cloud_cover_mean\":[50.0,60.0,70.0,80.0,90.0],\"wind_speed_10m_max\":[15.0,16.0,17.0,18.0,19.0],\"wind_gusts_10m_max\":[20.0,21.0,22.0,23.0,24.0],\"uv_index_max\":[5.0,6.0,7.0,8.0,9.0]}}";
        _fakeHttpHandler.StatusCode = HttpStatusCode.OK;
        _fakeHttpHandler.ResponseContent = jsonResponse;

        // Act
        var result = await _provider.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.CurrentConditions);
        Assert.IsNotNull(result.CurrentConditions.Temperature);
        Assert.AreEqual(20.5, result.CurrentConditions.Temperature.Celsius);
    }

    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        var location = new Location("TestLocation", "TestRegion", "TestCountry", 52.5200, 13.4050, "Europe/Berlin");
        _fakeHttpHandler.StatusCode = HttpStatusCode.InternalServerError;
        _fakeHttpHandler.ResponseContent = "Internal Server Error";

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _provider.GetWeatherForecastAsync(location, CancellationToken.None));
    }
}