using Microsoft.VisualStudio.TestTools.UnitTesting;
using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public class SunscreenRecommendationTests
{
    [DataTestMethod]
    [DataRow(1.0, "Kein Sonnenschutz erforderlich.")]
    [DataRow(4.0, "Sonnenschutz mit LSF 15–30 empfohlen.")]
    [DataRow(6.0, "LSF 30–50 verwenden, mittags Schatten suchen.")]
    [DataRow(9.0, "LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken.")]
    [DataRow(11.0, "LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz.")]
    public void SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel(double uvIndexValue, string expectedText)
    {
        // Arrange
        var uvIndex = new UvIndex(uvIndexValue);
        
        // Act
        var result = SunscreenRecommendation.For(uvIndex);
        
        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedText, result.Text);
    }
    
    [DataTestMethod]
    [DataRow(2.4, "Kein Sonnenschutz erforderlich.")] // 2.4 rounds to 2 -> Low
    [DataRow(2.5, "Sonnenschutz mit LSF 15–30 empfohlen.")] // 2.5 rounds to 3 -> Moderate
    [DataRow(5.5, "LSF 30–50 verwenden, mittags Schatten suchen.")] // 5.5 rounds to 6 -> High
    [DataRow(10.5, "LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz.")] // 10.5 rounds to 11 -> Extreme
    public void UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel(double uvIndexValue, string expectedText)
    {
        // Arrange
        var uvIndex = new UvIndex(uvIndexValue);
        
        // Act
        var result = SunscreenRecommendation.For(uvIndex);
        
        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedText, result.Text);
    }
    
    [TestMethod]
    public void SunscreenRecommendation_EC04b_WhenUvIndexUnknown_ReturnsNoRecommendation()
    {
        // Act
        var result = SunscreenRecommendation.For(null);
        
        // Assert
        Assert.IsNull(result);
    }
    
    [DataTestMethod]
    [DataRow(-1.0)]
    [DataRow(double.NaN)]
    [DataRow(double.PositiveInfinity)]
    public void UvIndex_EC04c_WhenInvalidValue_ThrowsArgumentOutOfRangeException(double invalidValue)
    {
        // Act & Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => new UvIndex(invalidValue));
    }
}