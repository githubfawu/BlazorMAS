using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

/// <summary>
/// Tests for UC-04 (ShowSunscreenRecommendation) and its edge cases EC-04a, EC-04b,
/// EC-04c: <see cref="UvIndex"/>, <see cref="UvRiskLevel"/> and
/// <see cref="SunscreenRecommendation"/>.
/// </summary>
[TestClass]
public sealed class SunscreenRecommendationTests
{
    // UC-04: each UV index maps to the WHO level and the matching German text.
    [TestMethod]
    [DynamicData(nameof(Uc04Data))]
    public void SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel(double uvValue, UvRiskLevel expectedLevel, string expectedText)
    {
        // Arrange
        var uvIndex = new UvIndex(uvValue);

        // Act
        var recommendation = SunscreenRecommendation.For(uvIndex);

        // Assert
        Assert.AreEqual(expectedLevel, uvIndex.RiskLevel);
        Assert.IsNotNull(recommendation);
        Assert.AreEqual(expectedText, recommendation!.Text);
    }

    public static IEnumerable<object[]> Uc04Data()
    {
        yield return [0d, UvRiskLevel.Low, "Kein Sonnenschutz erforderlich."];
        yield return [2d, UvRiskLevel.Low, "Kein Sonnenschutz erforderlich."];
        yield return [3d, UvRiskLevel.Moderate, "Sonnenschutz mit LSF 15–30 empfohlen."];
        yield return [5d, UvRiskLevel.Moderate, "Sonnenschutz mit LSF 15–30 empfohlen."];
        yield return [6d, UvRiskLevel.High, "LSF 30–50 verwenden, mittags Schatten suchen."];
        yield return [7d, UvRiskLevel.High, "LSF 30–50 verwenden, mittags Schatten suchen."];
        yield return [8d, UvRiskLevel.VeryHigh, "LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken."];
        yield return [10d, UvRiskLevel.VeryHigh, "LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken."];
        yield return [11d, UvRiskLevel.Extreme, "LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz."];
        yield return [12d, UvRiskLevel.Extreme, "LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz."];
    }

    // EC-04a: the upper-class boundary belongs to the higher level (3, 6, 8, 11).
    [TestMethod]
    [DynamicData(nameof(Ec04aData))]
    public void UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel(double uvValue, UvRiskLevel expectedLevel)
    {
        // Arrange
        var uvIndex = new UvIndex(uvValue);

        // Act
        var level = uvIndex.RiskLevel;

        // Assert
        Assert.AreEqual(expectedLevel, level);
    }

    public static IEnumerable<object[]> Ec04aData()
    {
        yield return [2d, UvRiskLevel.Low];
        yield return [3d, UvRiskLevel.Moderate];
        yield return [5d, UvRiskLevel.Moderate];
        yield return [6d, UvRiskLevel.High];
        yield return [7d, UvRiskLevel.High];
        yield return [8d, UvRiskLevel.VeryHigh];
        yield return [10d, UvRiskLevel.VeryHigh];
        yield return [11d, UvRiskLevel.Extreme];
    }

    // EC-04b: an unknown UV index (null) yields no recommendation.
    [TestMethod]
    public void SunscreenRecommendation_EC04b_WhenUvIndexUnknown_ReturnsNoRecommendation()
    {
        // Arrange
        UvIndex? uvIndex = null;

        // Act
        var recommendation = SunscreenRecommendation.For(uvIndex);

        // Assert
        Assert.IsNull(recommendation);
    }

    // EC-04c: a negative UV index is rejected.
    [TestMethod]
    [DynamicData(nameof(Ec04cData))]
    public void UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException(double uvValue)
    {
        // Arrange & Act & Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new UvIndex(uvValue));
    }

    public static IEnumerable<object[]> Ec04cData()
    {
        yield return [-0.5d];
        yield return [-1d];
        yield return [-100d];
    }
}
