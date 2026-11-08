using Microsoft.VisualStudio.TestTools.UnitTesting;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public class DailyForecastTests
{
    [TestMethod]
    public void DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh()
    {
        // Arrange
        var date = DateOnly.FromDateTime(DateTime.Today);
        var minTemp = new Temperature(10);
        var maxTemp = new Temperature(20);
        var cloudCover = new CloudCover(30);
        var windPeak = new WindSpeed(15);
        var gustPeak = new WindSpeed(25);
        var uvIndex = new UvIndex(5.0);

        // Act
        var forecast = new DailyForecast(date, minTemp, maxTemp, cloudCover, windPeak, gustPeak, uvIndex);

        // Assert
        Assert.AreEqual(windPeak, forecast.WindPeak);
        Assert.AreEqual(gustPeak, forecast.GustPeak);
    }

    [TestMethod]
    public void DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation()
    {
        // Arrange
        var date = DateOnly.FromDateTime(DateTime.Today);
        var minTemp = new Temperature(10);
        var maxTemp = new Temperature(20);
        var cloudCover = new CloudCover(30);
        var windPeak = new WindSpeed(15);
        var gustPeak = new WindSpeed(25);

        // Act
        var forecast = new DailyForecast(date, minTemp, maxTemp, cloudCover, windPeak, gustPeak, null);

        // Assert
        Assert.IsNull(forecast.UvIndex);
        Assert.IsNull(forecast.SunscreenRecommendation);
    }

    [TestMethod]
    public void DailyForecast_UC02_WhenMinGreaterThanMax_ThrowsArgumentException()
    {
        // Arrange
        var date = DateOnly.FromDateTime(DateTime.Today);
        var minTemp = new Temperature(20); // Greater than maxTemp
        var maxTemp = new Temperature(10);
        var cloudCover = new CloudCover(30);
        var windPeak = new WindSpeed(15);
        var gustPeak = new WindSpeed(25);
        var uvIndex = new UvIndex(5.0);

        // Act & Assert
        Assert.ThrowsException<ArgumentException>(() => new DailyForecast(date, minTemp, maxTemp, cloudCover, windPeak, gustPeak, uvIndex));
    }
}