using System.Net;
using BlazorMAS.Domain.Exceptions;
using BlazorMAS.Domain.Locations;
using BlazorMAS.Domain.WeatherForecasts;
using BlazorMAS.Infrastructure.OpenMeteo;
using BlazorMAS.Infrastructure.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Infrastructure.Tests.OpenMeteo;

/// <summary>
/// UC-02 / EC-02a of ViewForecast against <see cref="OpenMeteoWeatherForecastProvider"/>,
/// using the hand-written <see cref="FakeHttpMessageHandler"/> and an inline 5-day JSON
/// fixture instead of a real HTTP call (decision 6).
/// </summary>
[TestClass]
public sealed class OpenMeteoWeatherForecastProviderTests
{
    /// <summary>Canned Open-Meteo response: current conditions plus five consecutive days (decision 6).</summary>
    private const string FIVE_DAY_JSON = /*lang=json,strict*/ """
        {
          "current": { "temperature_2m": 7.4 },
          "daily": {
            "time": ["2026-11-07", "2026-11-08", "2026-11-09", "2026-11-10", "2026-11-11"],
            "temperature_2m_max": [9.1, 8.2, 7.5, 6.8, 9.9],
            "temperature_2m_min": [1.2, 0.5, -1.0, -2.5, 2.0],
            "cloud_cover_mean": [12.4, 45.5, 62.2, 87.6, 20.5],
            "wind_speed_10m_max": [14.3, 22.1, 9.0, 31.7, 5.5],
            "wind_gusts_10m_max": [35.2, 48.0, 18.6, 62.4, 11.1],
            "uv_index_max": [1.2, 0.8, null, 2.1, 1.5]
          }
        }
        """;

    private FakeHttpMessageHandler _handler = null!;
    private HttpClient _httpClient = null!;
    private OpenMeteoWeatherForecastProvider _provider = null!;

    private static Location Berlin() =>
        new("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");

    [TestInitialize]
    public void Setup()
    {
        _handler = new FakeHttpMessageHandler { ResponseBody = FIVE_DAY_JSON };
        _httpClient = new HttpClient(_handler)
        {
            BaseAddress = new Uri(OpenMeteoWeatherForecastProvider.BASE_ADDRESS),
        };
        _provider = new OpenMeteoWeatherForecastProvider(_httpClient, NullLogger<OpenMeteoWeatherForecastProvider>.Instance);
    }

    [TestCleanup]
    public void Cleanup() => _httpClient.Dispose();

    // UC-02: happy path — the forecast for the selected location yields five daily forecasts
    // with consecutive dates and the provider values mapped (decision 3: cloud cover rounded
    // away from zero; a null uv_index_max stays null, EC-02b).
    [TestMethod]
    public async Task WeatherForecast_UC02_ForSelectedLocation_ReturnsFiveDailyForecasts()
    {
        // Arrange
        var location = Berlin();

        // Act
        var result = await _provider.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert — the coordinates are sent culture-invariant for the selected location.
        Assert.HasCount(1, _handler.RequestedUris);
        StringAssert.Contains(_handler.RequestedUris[0], "latitude=52.52");
        StringAssert.Contains(_handler.RequestedUris[0], "longitude=13.405");
        StringAssert.Contains(_handler.RequestedUris[0], "timezone=Europe%2FBerlin");
        StringAssert.Contains(_handler.RequestedUris[0], $"forecast_days={WeatherForecast.DAY_COUNT}");

        Assert.AreEqual(location, result.Location);
        Assert.HasCount(5, result.DailyForecasts);
        for (var i = 0; i < 5; i++)
        {
            Assert.AreEqual(new DateOnly(2026, 11, 07).AddDays(i), result.DailyForecasts[i].Date);
        }

        var today = result.DailyForecasts[0];
        Assert.AreEqual(1.2, today.MinTemperature.Celsius);
        Assert.AreEqual(9.1, today.MaxTemperature.Celsius);
        Assert.AreEqual(12, today.CloudCover.Percent);
        Assert.AreEqual(14.3, today.WindPeak.KilometersPerHour);
        Assert.AreEqual(35.2, today.GustPeak.KilometersPerHour);
        Assert.AreEqual(1.2, today.UvIndex!.Value);

        // Decision 3: 45.5 rounds away from zero to 46; a null uv_index_max stays null.
        Assert.AreEqual(46, result.DailyForecasts[1].CloudCover.Percent);
        Assert.IsNull(result.DailyForecasts[2].UvIndex);
    }

    // UC-02 step 2: today's card shows the current temperature in °C from the provider response.
    [TestMethod]
    public async Task WeatherForecast_UC02_Today_IncludesCurrentTemperatureInCelsius()
    {
        // Arrange
        var location = Berlin();

        // Act
        var result = await _provider.GetWeatherForecastAsync(location, CancellationToken.None);

        // Assert
        Assert.AreEqual(7.4, result.CurrentConditions.Temperature.Celsius);
    }

    // EC-02a: the provider answers with a server error (status 500, decision 6) →
    // WeatherProviderUnavailableException.
    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenProviderUnavailable_ThrowsWeatherProviderUnavailableException()
    {
        // Arrange
        _handler.StatusCode = HttpStatusCode.InternalServerError;
        var location = Berlin();

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<WeatherProviderUnavailableException>(
            () => _provider.GetWeatherForecastAsync(location, CancellationToken.None));
        Assert.IsInstanceOfType(exception.InnerException, typeof(HttpRequestException));
    }
}
