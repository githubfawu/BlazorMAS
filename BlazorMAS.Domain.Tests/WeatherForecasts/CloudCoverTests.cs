using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class CloudCoverTests
{
	// UC-02: Each class boundary maps to the expected level
	[TestMethod]
	[DataRow(0, CloudCoverLevel.Clear)]
	[DataRow(20, CloudCoverLevel.Clear)]
	[DataRow(21, CloudCoverLevel.Fair)]
	[DataRow(50, CloudCoverLevel.Fair)]
	[DataRow(51, CloudCoverLevel.Cloudy)]
	[DataRow(80, CloudCoverLevel.Cloudy)]
	[DataRow(81, CloudCoverLevel.Overcast)]
	[DataRow(100, CloudCoverLevel.Overcast)]
	public void CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel(int percent, CloudCoverLevel expected)
	{
		// Arrange
		var cloudCover = new CloudCover(percent);

		// Act
		var level = cloudCover.Level;

		// Assert
		Assert.AreEqual(expected, level);
	}
}
