using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class DailyForecastTests
{
    // UC-02: Wind peak and gust peak are exposed in km/h (UC-02 step 2).
    [TestMethod]
    [DataRow(0, 0)]
    [DataRow(12.5, 30)]
    [DataRow(40, 75.5)]
    [DataRow(120, 150)]
    public void DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh(double windPeakKmh, double gustPeakKmh)
    {
        // Arrange
        var forecast = new DailyForecast(
            DateOnly.FromDateTime(DateTime.Today),
            new Temperature(5),
            new Temperature(15),
            new CloudCover(50),
            new WindSpeed(windPeakKmh),
            new WindSpeed(gustPeakKmh),
            new UvIndex(3));

        // Act
        var windPeak = forecast.WindPeak;
        var gustPeak = forecast.GustPeak;

        // Assert
        Assert.AreEqual(windPeakKmh, windPeak.KilometersPerHour);
        Assert.AreEqual(gustPeakKmh, gustPeak.KilometersPerHour);
    }

    // EC-02b: UV index missing — no sunscreen recommendation (decision 3).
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
            new WindSpeed(20),
            uvIndex: null);

        // Act
        var uvIndex = forecast.UvIndex;
        var recommendation = forecast.SunscreenRecommendation;

        // Assert
        Assert.IsNull(uvIndex);
        Assert.IsNull(recommendation);
    }
}
