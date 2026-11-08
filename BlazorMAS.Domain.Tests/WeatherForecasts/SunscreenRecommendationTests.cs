using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class SunscreenRecommendationTests
{
	// UC-04: Each WHO level maps to its German recommendation
	[TestMethod]
	[DataRow(1.0, "Kein Sonnenschutz erforderlich.")]
	[DataRow(4.0, "Sonnenschutz mit LSF 15–30 empfohlen.")]
	[DataRow(6.5, "LSF 30–50 verwenden, mittags Schatten suchen.")]
	[DataRow(9.0, "LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken.")]
	[DataRow(12.0, "LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz.")]
	public void SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel(double value, string expectedText)
	{
		// Arrange
		var uvIndex = new UvIndex(value);

		// Act
		var recommendation = SunscreenRecommendation.For(uvIndex);

		// Assert
		Assert.IsNotNull(recommendation);
		Assert.AreEqual(expectedText, recommendation.Text);
	}

	// EC-04a: Upper-class boundary belongs to the higher level
	[TestMethod]
	[DataRow(2.0, UvRiskLevel.Low)]
	[DataRow(3.0, UvRiskLevel.Moderate)]
	[DataRow(5.0, UvRiskLevel.Moderate)]
	[DataRow(6.0, UvRiskLevel.High)]
	[DataRow(7.0, UvRiskLevel.High)]
	[DataRow(8.0, UvRiskLevel.VeryHigh)]
	[DataRow(10.0, UvRiskLevel.VeryHigh)]
	[DataRow(11.0, UvRiskLevel.Extreme)]
	[DataRow(2.5, UvRiskLevel.Moderate)]
	[DataRow(2.4, UvRiskLevel.Low)]
	public void UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel(double value, UvRiskLevel expected)
	{
		// Arrange
		var uvIndex = new UvIndex(value);

		// Act
		var level = uvIndex.RiskLevel;

		// Assert
		Assert.AreEqual(expected, level);
	}

	// EC-04b: Unknown UV index
	[TestMethod]
	public void SunscreenRecommendation_EC04b_WhenUvIndexUnknown_ReturnsNoRecommendation()
	{
		// Arrange
		UvIndex? unknown = null;

		// Act
		var recommendation = SunscreenRecommendation.For(unknown);

		// Assert
		Assert.IsNull(recommendation);
	}

	// EC-04c: Negative UV index
	[TestMethod]
	[DataRow(-0.1)]
	[DataRow(-5.0)]
	[DataRow(double.NaN)]
	[DataRow(double.PositiveInfinity)]
	public void UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException(double value)
	{
		// Arrange
		Func<UvIndex> create = () => new UvIndex(value);

		// Act & Assert
		Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => create());
	}
}
