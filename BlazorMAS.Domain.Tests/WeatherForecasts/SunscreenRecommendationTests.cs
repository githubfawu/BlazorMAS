using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

/// <summary>
/// UC-04 ShowSunscreenRecommendation and its edge cases EC-04a / EC-04b / EC-04c against
/// <see cref="SunscreenRecommendation"/>, <see cref="UvRiskLevel"/> and <see cref="UvIndex"/>.
/// </summary>
[TestClass]
public sealed class SunscreenRecommendationTests
{
    private const string LowText = "Kein Sonnenschutz erforderlich.";
    private const string ModerateText = "Sonnenschutz mit LSF 15–30 empfohlen.";
    private const string HighText = "LSF 30–50 verwenden, mittags Schatten suchen.";
    private const string VeryHighText = "LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken.";
    private const string ExtremeText = "LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz.";

    /// <summary>
    /// UC-04: every WHO risk level of a UV index yields the matching German recommendation
    /// (decision 4). Rows also cover decision 1: provider values are decimals, so the value is
    /// rounded away from zero before classification.
    /// </summary>
    [TestMethod]
    [DataRow(0.0, LowText)]
    [DataRow(1.4, LowText)]
    [DataRow(2.0, LowText)]
    [DataRow(2.4, LowText)]
    [DataRow(2.5, ModerateText)]
    [DataRow(2.6, ModerateText)]
    [DataRow(3.0, ModerateText)]
    [DataRow(5.0, ModerateText)]
    [DataRow(6.0, HighText)]
    [DataRow(7.4, HighText)]
    [DataRow(8.0, VeryHighText)]
    [DataRow(10.0, VeryHighText)]
    [DataRow(11.0, ExtremeText)]
    [DataRow(14.3, ExtremeText)]
    public void SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel(double uvIndexValue, string expectedText)
    {
        // Arrange
        var uvIndex = new UvIndex(uvIndexValue);

        // Act
        var recommendation = SunscreenRecommendation.For(uvIndex);

        // Assert
        Assert.IsNotNull(recommendation);
        Assert.AreEqual(expectedText, recommendation.Text);
    }

    /// <summary>
    /// EC-04a: a UV index exactly at a boundary belongs to the higher level — one row per
    /// boundary pair (2/3, 5/6, 7/8, 10/11) per decision 5.
    /// </summary>
    [TestMethod]
    [DataRow(2.0, UvRiskLevel.Low, 3.0, UvRiskLevel.Moderate)]
    [DataRow(5.0, UvRiskLevel.Moderate, 6.0, UvRiskLevel.High)]
    [DataRow(7.0, UvRiskLevel.High, 8.0, UvRiskLevel.VeryHigh)]
    [DataRow(10.0, UvRiskLevel.VeryHigh, 11.0, UvRiskLevel.Extreme)]
    public void UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel(
        double belowBoundary, UvRiskLevel expectedBelow, double atBoundary, UvRiskLevel expectedAtBoundary)
    {
        // Arrange
        var below = new UvIndex(belowBoundary);
        var at = new UvIndex(atBoundary);

        // Act
        var actualBelow = below.RiskLevel;
        var actualAt = at.RiskLevel;

        // Assert
        Assert.AreEqual(expectedBelow, actualBelow);
        Assert.AreEqual(expectedAtBoundary, actualAt);
    }

    /// <summary>
    /// EC-04b: an unknown UV index (represented by <see langword="null"/>, decision 3) yields no
    /// recommendation.
    /// </summary>
    [TestMethod]
    public void SunscreenRecommendation_EC04b_WhenUvIndexUnknown_ReturnsNoRecommendation()
    {
        // Arrange
        UvIndex? unknownUvIndex = null;

        // Act
        var recommendation = SunscreenRecommendation.For(unknownUvIndex);

        // Assert
        Assert.IsNull(recommendation);
    }

    /// <summary>
    /// EC-04c / decision 2: a negative, <see cref="double.NaN"/> or infinite UV index is rejected
    /// by the constructor.
    /// </summary>
    [TestMethod]
    [DataRow(-0.1)]
    [DataRow(-1.0)]
    [DataRow(-12.0)]
    [DataRow(double.NaN)]
    [DataRow(double.PositiveInfinity)]
    [DataRow(double.NegativeInfinity)]
    public void UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException(double value)
    {
        // Arrange — the invalid value comes from the row.

        // Act & Assert
        _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new UvIndex(value));
    }
}
