using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class CloudCoverTests
{
    // UC-02: Cloud cover percent maps to the expected CloudCoverLevel (decision 2).
    [TestMethod]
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

        // Act
        var level = cloudCover.Level;

        // Assert
        Assert.AreEqual(expectedLevel, level);
    }

    // UC-02: Percent outside 0–100 — ArgumentOutOfRangeException (decision 1).
    [TestMethod]
    [DataRow(-1)]
    [DataRow(-100)]
    [DataRow(101)]
    [DataRow(1000)]
    public void CloudCover_UC02_WhenPercentOutOfRange_ThrowsArgumentOutOfRangeException(int percent)
    {
        // Arrange & Act
        Action act = () => _ = new CloudCover(percent);

        // Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act);
    }
}
