using BlazorMAS.Domain.WeatherForecasts;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class CloudCoverTests
{
    [TestMethod]
    public void CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel()
    {
        // Test CloudCoverLevel mapping for various percent values
        var testCases = new[]
        {
            new { Percent = 0, ExpectedLevel = CloudCoverLevel.Clear },
            new { Percent = 20, ExpectedLevel = CloudCoverLevel.Clear },
            new { Percent = 21, ExpectedLevel = CloudCoverLevel.Fair },
            new { Percent = 50, ExpectedLevel = CloudCoverLevel.Fair },
            new { Percent = 51, ExpectedLevel = CloudCoverLevel.Cloudy },
            new { Percent = 80, ExpectedLevel = CloudCoverLevel.Cloudy },
            new { Percent = 81, ExpectedLevel = CloudCoverLevel.Overcast },
            new { Percent = 100, ExpectedLevel = CloudCoverLevel.Overcast }
        };

        foreach (var testCase in testCases)
        {
            var cloudCover = new CloudCover(testCase.Percent);
            Assert.AreEqual(testCase.ExpectedLevel, cloudCover.Level);
        }
    }
}