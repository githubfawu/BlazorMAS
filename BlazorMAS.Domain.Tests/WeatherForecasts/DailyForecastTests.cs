using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class DailyForecastTests
{
    [TestMethod]
    public void DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh()
    {
        // Arrange
        var date = new DateOnly(2026, 11, 9);
        var minTemp = new Temperature(10.0);
        var maxTemp = new Temperature(20.0);
        var cloudCover = new CloudCover(50);
        var windPeak = new WindSpeed(15.5);
        var gustPeak = new WindSpeed(25.0);
        var uvIndex = new UvIndex(3.5);
        
        // Act
        var dailyForecast = new DailyForecast(date, minTemp, maxTemp, cloudCover, windPeak, gustPeak, uvIndex);
        
        // Assert
        Assert.AreEqual(15.5, dailyForecast.WindPeak.KilometersPerHour);
        Assert.AreEqual(25.0, dailyForecast.GustPeak.KilometersPerHour);
    }
    
    [TestMethod]
    public void DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation()
    {
        // Arrange
        var date = new DateOnly(2026, 11, 9);
        var minTemp = new Temperature(10.0);
        var maxTemp = new Temperature(20.0);
        var cloudCover = new CloudCover(50);
        var windPeak = new WindSpeed(15.5);
        var gustPeak = new WindSpeed(25.0);
        
        // Act - Create DailyForecast with null UvIndex
        var dailyForecast = new DailyForecast(date, minTemp, maxTemp, cloudCover, windPeak, gustPeak, null);
        
        // Assert
        Assert.IsNull(dailyForecast.UvIndex);
        Assert.IsNull(dailyForecast.SunscreenRecommendation);
    }
}