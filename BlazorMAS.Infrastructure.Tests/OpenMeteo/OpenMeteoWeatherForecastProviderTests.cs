using System.Net;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.OpenMeteo;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

/// <summary>
/// Tests for <see cref="OpenMeteoWeatherForecastProvider"/> (UC-02, EC-02a).
/// </summary>
[TestClass]
public sealed class OpenMeteoWeatherForecastProviderTests
{
    private FakeHttpMessageHandler _handler = null!;
    private HttpClient _httpClient = null!;
    private OpenMeteoWeatherForecastProvider _sut = null!;
    private Location _location = null!;

    [TestInitialize]
    public void Setup()
    {
        _handler = new FakeHttpMessageHandler();
        _httpClient = new HttpClient(_handler)
        {
            BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS)
        };
        _sut = new OpenMeteoWeatherForecastProvider(_httpClient, NullLogger<OpenMeteoWeatherForecastProvider>.Instance);
        _location = new Location("Frankfurt", "Hessen", "Deutschland", 50.1109, 8.6821, "Europe/Berlin");
    }

    [TestCleanup]
    public void Cleanup()
    {
        _httpClient.Dispose();
    }

    // UC-02: valid 5-day response — five daily forecasts for the selected location.
    [TestMethod]
    public async Task WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts()
    {
        // Arrange
        _handler.Response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(ForecastJson) };

        // Act
        var result = await _sut.GetWeatherForecastAsync(_location, CancellationToken.None);

        // Assert
        Assert.AreEqual(WeatherForecast.DAY_COUNT, result.DailyForecasts.Count);
        Assert.AreEqual(_location, result.Location);
        Assert.AreEqual(new DateOnly(2026, 11, 9), result.DailyForecasts[0].Date);
        Assert.AreEqual(new DateOnly(2026, 11, 13), result.DailyForecasts[4].Date);
        Assert.AreEqual(15.2, result.DailyForecasts[0].MaxTemperature.Celsius);
        Assert.AreEqual(8.1, result.DailyForecasts[0].MinTemperature.Celsius);
        Assert.AreEqual(46, result.DailyForecasts[0].CloudCover.Percent);
        Assert.AreEqual(20.5, result.DailyForecasts[0].WindPeak.KilometersPerHour);
        Assert.AreEqual(35.0, result.DailyForecasts[0].GustPeak.KilometersPerHour);
        Assert.AreEqual(3.2, result.DailyForecasts[0].UvIndex!.Value);
        Assert.IsNull(result.DailyForecasts[2].UvIndex);
        Assert.IsNotNull(_handler.LastRequest);
        var query = _handler.LastRequest!.RequestUri!.Query;
        StringAssert.Contains(query, "latitude=50.1109");
        StringAssert.Contains(query, "longitude=8.6821");
        StringAssert.Contains(query, "timezone=Europe%2FBerlin");
        StringAssert.Contains(query, "forecast_days=5");
    }

    // UC-02: today's card — current temperature in °C plus min/max, cloud cover, wind, gust, UV.
    [TestMethod]
    public async Task WeatherForecast_UC02_Today_IncludesCurrentTemperatureInCelsius()
    {
        // Arrange
        _handler.Response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(ForecastJson) };

        // Act
        var result = await _sut.GetWeatherForecastAsync(_location, CancellationToken.None);

        // Assert
        Assert.AreEqual(12.5, result.CurrentConditions.Temperature.Celsius);
        Assert.AreEqual(15.2, result.DailyForecasts[0].MaxTemperature.Celsius);
        Assert.AreEqual(8.1, result.DailyForecasts[0].MinTemperature.Celsius);
        Assert.AreEqual(46, result.DailyForecasts[0].CloudCover.Percent);
        Assert.AreEqual(20.5, result.DailyForecasts[0].WindPeak.KilometersPerHour);
        Assert.AreEqual(35.0, result.DailyForecasts[0].GustPeak.KilometersPerHour);
        Assert.AreEqual(3.2, result.DailyForecasts[0].UvIndex!.Value);
    }

    // EC-02a: provider returns an error status — WeatherProviderUnavailableException.
    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        _handler.Response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("Internal Server Error")
        };

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _sut.GetWeatherForecastAsync(_location, CancellationToken.None));
    }

    /// <summary>
    /// Inline 5-day Open-Meteo forecast fixture (decision 6); <c>uv_index_max</c> is
    /// <c>null</c> on the third day (EC-02b).
    /// </summary>
    private const string ForecastJson = """
        {
          "current": { "temperature_2m": 12.5 },
          "daily": {
            "time": ["2026-11-09", "2026-11-10", "2026-11-11", "2026-11-12", "2026-11-13"],
            "temperature_2m_max": [15.2, 14.1, 13.0, 12.4, 11.8],
            "temperature_2m_min": [8.1, 7.5, 6.9, 6.2, 5.4],
            "cloud_cover_mean": [45.6, 50.4, 75.0, 90.2, 10.0],
            "wind_speed_10m_max": [20.5, 25.0, 30.2, 18.7, 12.3],
            "wind_gusts_10m_max": [35.0, 40.5, 48.9, 30.1, 22.0],
            "uv_index_max": [3.2, 2.8, null, 1.5, 0.8]
          }
        }
        """;
}
