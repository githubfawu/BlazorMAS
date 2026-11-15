using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

[TestClass]
public sealed class OpenMeteoWeatherForecastProviderTests
{
    private FakeHttpMessageHandler _handler = null!;
    private OpenMeteoWeatherForecastProvider _sut = null!;

    [TestInitialize]
    public void Setup()
    {
        _handler = new FakeHttpMessageHandler();
        _sut = CreateProvider();
    }

    private OpenMeteoWeatherForecastProvider CreateProvider()
    {
        var client = new HttpClient(_handler)
        {
            BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS),
            Timeout = OpenMeteoWeatherForecastProvider.Timeout,
        };
        return new OpenMeteoWeatherForecastProvider(client, NullLogger<OpenMeteoWeatherForecastProvider>.Instance);
    }

    // UC-02: A valid 5-day response is mapped to a weather forecast with five daily forecasts.
    [TestMethod]
    [DataRow("Berlin", null, "Germany", 52.52, 13.405, "Europe/Berlin")]
    [DataRow("Munich", "Bavaria", "Germany", 48.1351, 11.582, "Europe/Berlin")]
    public async Task WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts(
        string name, string? region, string country, double latitude, double longitude, string? timeZone)
    {
        // Arrange
        _handler.Response = CreateOkResponse(12.5);
        var location = new Location(name, region, country, latitude, longitude, timeZone);

        // Act
        var result = await _sut.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert
        Assert.AreEqual(WeatherForecast.DAY_COUNT, result.DailyForecasts.Count);
        Assert.AreEqual(new DateOnly(2026, 11, 15), result.DailyForecasts[0].Date);
        Assert.AreEqual(new DateOnly(2026, 11, 19), result.DailyForecasts[4].Date);
        Assert.AreEqual(8.1, result.DailyForecasts[0].MinTemperature.Celsius);
        Assert.AreEqual(14.2, result.DailyForecasts[0].MaxTemperature.Celsius);
        Assert.AreEqual(46, result.DailyForecasts[0].CloudCover.Percent);
        Assert.AreEqual(20.5, result.DailyForecasts[0].WindPeak.KilometersPerHour);
        Assert.AreEqual(35.5, result.DailyForecasts[0].GustPeak.KilometersPerHour);
        var uvIndex = result.DailyForecasts[0].UvIndex;
        Assert.IsNotNull(uvIndex);
        Assert.AreEqual(3.5, uvIndex.Value);
        Assert.IsNull(result.DailyForecasts[3].UvIndex);
    }

    // UC-02: Today's card includes the current temperature in °C.
    [TestMethod]
    [DataRow(12.5)]
    [DataRow(-3.2)]
    public async Task WeatherForecast_UC02_Today_IncludesCurrentTemperatureInCelsius(double currentTemperature)
    {
        // Arrange
        _handler.Response = CreateOkResponse(currentTemperature);
        var location = new Location("Berlin", null, "Germany", 52.52, 13.405, "Europe/Berlin");

        // Act
        var result = await _sut.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert
        Assert.AreEqual(currentTemperature, result.CurrentConditions.Temperature.Celsius);
        Assert.AreEqual(new DateOnly(2026, 11, 15), result.DailyForecasts[0].Date);
    }

    // EC-02a: Provider error status or unreachable — WeatherProviderUnavailableException is thrown.
    [TestMethod]
    [DataRow("error-status")]
    [DataRow("network-failure")]
    public async Task WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException(string failureMode)
    {
        // Arrange
        if (failureMode == "error-status")
        {
            _handler.Response = new HttpResponseMessage(HttpStatusCode.InternalServerError);
        }
        else
        {
            _handler.Failure = new HttpRequestException("Connection refused.");
        }

        var location = new Location("Berlin", null, "Germany", 52.52, 13.405, "Europe/Berlin");

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _sut.GetWeatherForecastAsync(location, CancellationToken.None));
    }

    private const string ForecastJsonTemplate = """
        {
          "current": { "temperature_2m": {currentTemperature} },
          "daily": {
            "time": ["2026-11-15", "2026-11-16", "2026-11-17", "2026-11-18", "2026-11-19"],
            "temperature_2m_max": [14.2, 15.0, 13.5, 12.8, 11.9],
            "temperature_2m_min": [8.1, 9.4, 7.2, 6.5, 5.8],
            "cloud_cover_mean": [45.5, 10.0, 80.4, 100.0, 20.0],
            "wind_speed_10m_max": [20.5, 25.0, 30.2, 18.7, 15.3],
            "wind_gusts_10m_max": [35.5, 40.0, 45.2, 30.7, 25.3],
            "uv_index_max": [3.5, 4.0, 2.2, null, 1.0]
          }
        }
        """;

    private static HttpResponseMessage CreateOkResponse(double currentTemperature)
    {
        var json = ForecastJsonTemplate.Replace(
            "{currentTemperature}",
            currentTemperature.ToString(CultureInfo.InvariantCulture));
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
    }
}
