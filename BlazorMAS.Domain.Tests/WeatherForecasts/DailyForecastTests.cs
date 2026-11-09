using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

/// <summary>
/// Tests for UC-02 (ViewForecast) and its edge case EC-02b:
/// <see cref="DailyForecast"/>.
/// </summary>
[TestClass]
public sealed class DailyForecastTests
{
    // UC-02: the daily forecast exposes the wind peak and gust peak in km/h.
    [TestMethod]
    [DynamicData(nameof(Uc02Data))]
    public void DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh(double windPeak, double gustPeak)
    {
        // Arrange
        var forecast = new DailyForecast(
            DateOnly.FromDateTime(DateTime.Today),
            new Temperature(5),
            new Temperature(15),
            new CloudCover(50),
            new WindSpeed(windPeak),
            new WindSpeed(gustPeak),
            new UvIndex(3));

        // Act
        var wind = forecast.WindPeak;
        var gust = forecast.GustPeak;

        // Assert
        Assert.AreEqual(windPeak, wind.KilometersPerHour);
        Assert.AreEqual(gustPeak, gust.KilometersPerHour);
    }

    public static IEnumerable<object[]> Uc02Data()
    {
        yield return [10d, 25d];
        yield return [0d, 0d];
        yield return [38.5d, 62.25d];
    }

    // EC-02b: a missing UV index (null) yields no sunscreen recommendation.
    [TestMethod]
    public void DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation()
    {
        // Arrange
        var forecast = new DailyForecast(
            DateOnly.FromDateTime(DateTime.Today),
            new Temperature(5),
            new Temperature(15),
            new CloudCover(50),
            new WindSpeed(10),
            new WindSpeed(25),
            uvIndex: null);

        // Act
        var recommendation = forecast.SunscreenRecommendation;

        // Assert
        Assert.IsNull(forecast.UvIndex);
        Assert.IsNull(recommendation);
    }
}
