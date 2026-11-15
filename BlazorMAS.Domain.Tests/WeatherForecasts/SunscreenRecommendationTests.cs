using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class SunscreenRecommendationTests
{
    // UC-04: A UV index maps to the WHO risk level and the matching German text.
    [TestMethod]
    [DataRow(0.0, UvRiskLevel.Low, "Kein Sonnenschutz erforderlich.")]
    [DataRow(2.0, UvRiskLevel.Low, "Kein Sonnenschutz erforderlich.")]
    [DataRow(4.0, UvRiskLevel.Moderate, "Sonnenschutz mit LSF 15–30 empfohlen.")]
    [DataRow(6.5, UvRiskLevel.High, "LSF 30–50 verwenden, mittags Schatten suchen.")]
    [DataRow(9.0, UvRiskLevel.VeryHigh, "LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken.")]
    [DataRow(12.0, UvRiskLevel.Extreme, "LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz.")]
    public void SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel(double value, UvRiskLevel expectedLevel, string expectedText)
    {
        // Arrange
        var uvIndex = new UvIndex(value);

        // Act
        var recommendation = SunscreenRecommendation.For(uvIndex);

        // Assert
        Assert.AreEqual(expectedLevel, uvIndex.RiskLevel);
        Assert.IsNotNull(recommendation);
        Assert.AreEqual(expectedText, recommendation!.Text);
    }

    // EC-04a: Boundary values — the upper-class boundary belongs to the higher level.
    [TestMethod]
    [DataRow(2, UvRiskLevel.Low)]
    [DataRow(3, UvRiskLevel.Moderate)]
    [DataRow(5, UvRiskLevel.Moderate)]
    [DataRow(6, UvRiskLevel.High)]
    [DataRow(7, UvRiskLevel.High)]
    [DataRow(8, UvRiskLevel.VeryHigh)]
    [DataRow(10, UvRiskLevel.VeryHigh)]
    [DataRow(11, UvRiskLevel.Extreme)]
    public void UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel(double value, UvRiskLevel expectedLevel)
    {
        // Arrange
        var uvIndex = new UvIndex(value);

        // Act
        var level = uvIndex.RiskLevel;

        // Assert
        Assert.AreEqual(expectedLevel, level);
    }

    // EC-04b: Unknown UV index (null) — no recommendation.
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

    // EC-04c: Negative UV index — ArgumentOutOfRangeException.
    [TestMethod]
    [DataRow(-0.1)]
    [DataRow(-1)]
    [DataRow(-100)]
    public void UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException(double value)
    {
        // Arrange & Act
        Action act = () => _ = new UvIndex(value);

        // Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(act);
    }
}
