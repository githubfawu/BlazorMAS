using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
[DoNotParallelize]
public sealed class SunscreenRecommendationTests
{
    [TestMethod]
    public void SunscreenRecommendation_UC04_ForUvIndex_ReturnsRecommendationOfWhoLevel()
    {
        // Arrange
        var uvIndex = new UvIndex(5.0);
        
        // Act
        var recommendation = SunscreenRecommendation.For(uvIndex);
        
        // Assert
        Assert.IsNotNull(recommendation);
        Assert.AreEqual("Sonnenschutz mit LSF 15–30 empfohlen.", recommendation.Text);
    }
    
    [TestMethod]
    public void UvRiskLevel_EC04a_AtBoundaryValues_MapsToCorrectLevel()
    {
        // Arrange
        var testCases = new[]
        {
            new { UvValue = 2.0, ExpectedLevel = UvRiskLevel.Low },
            new { UvValue = 3.0, ExpectedLevel = UvRiskLevel.Moderate },
            new { UvValue = 5.0, ExpectedLevel = UvRiskLevel.Moderate },
            new { UvValue = 6.0, ExpectedLevel = UvRiskLevel.High },
            new { UvValue = 7.0, ExpectedLevel = UvRiskLevel.High },
            new { UvValue = 8.0, ExpectedLevel = UvRiskLevel.VeryHigh },
            new { UvValue = 10.0, ExpectedLevel = UvRiskLevel.VeryHigh },
            new { UvValue = 11.0, ExpectedLevel = UvRiskLevel.Extreme }
        };
        
        // Act & Assert
        foreach (var testCase in testCases)
        {
            var uvIndex = new UvIndex(testCase.UvValue);
            Assert.AreEqual(testCase.ExpectedLevel, uvIndex.RiskLevel);
        }
    }
    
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
    
    [TestMethod]
    public void UvIndex_EC04c_WhenNegative_ThrowsArgumentOutOfRangeException()
    {
        // Arrange & Act & Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new UvIndex(-1.0));
    }
}