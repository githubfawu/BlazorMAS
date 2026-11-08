using Microsoft.VisualStudio.TestTools.UnitTesting;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class CloudCoverTests
{
    [DataTestMethod]
    [DataRow(0, CloudCoverLevel.Clear)]
    [DataRow(20, CloudCoverLevel.Clear)]
    [DataRow(21, CloudCoverLevel.Fair)]
    [DataRow(50, CloudCoverLevel.Fair)]
    [DataRow(51, CloudCoverLevel.Cloudy)]
    [DataRow(80, CloudCoverLevel.Cloudy)]
    [DataRow(81, CloudCoverLevel.Overcast)]
    [DataRow(100, CloudCoverLevel.Overcast)]
    public void CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel(int percent, CloudCoverLevel expectedLevel)
    {
        // Arrange
        var cloudCover = new CloudCover(percent);
        
        // Act & Assert
        Assert.AreEqual(expectedLevel, cloudCover.Level);
    }
    
    [DataTestMethod]
    [DataRow(-1)] // Should throw ArgumentOutOfRangeException
    [DataRow(101)] // Should throw ArgumentOutOfRangeException
    public void CloudCover_UC02_WhenPercentBelowZeroOrAboveHundred_ThrowsArgumentOutOfRangeException(int invalidPercent)
    {
        // Act & Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new CloudCover(invalidPercent));
    }
}