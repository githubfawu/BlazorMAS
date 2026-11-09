using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

/// <summary>
/// Tests for UC-02 (ViewForecast): <see cref="CloudCover"/> and
/// <see cref="CloudCoverLevel"/>.
/// </summary>
[TestClass]
public sealed class CloudCoverTests
{
    // UC-02: each percent class boundary maps to the expected level (decision 2).
    [TestMethod]
    [DynamicData(nameof(Uc02Data))]
    public void CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel(int percent, CloudCoverLevel expectedLevel)
    {
        // Arrange
        var cloudCover = new CloudCover(percent);

        // Act
        var level = cloudCover.Level;

        // Assert
        Assert.AreEqual(expectedLevel, level);
    }

    public static IEnumerable<object[]> Uc02Data()
    {
        yield return [0, CloudCoverLevel.Clear];
        yield return [20, CloudCoverLevel.Clear];
        yield return [21, CloudCoverLevel.Fair];
        yield return [50, CloudCoverLevel.Fair];
        yield return [51, CloudCoverLevel.Cloudy];
        yield return [80, CloudCoverLevel.Cloudy];
        yield return [81, CloudCoverLevel.Overcast];
        yield return [100, CloudCoverLevel.Overcast];
    }
}
