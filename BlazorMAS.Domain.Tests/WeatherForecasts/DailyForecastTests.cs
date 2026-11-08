using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

[TestClass]
public sealed class DailyForecastTests
{
	// UC-02: wind peak and gust peak are exposed in km/h
	[TestMethod]
	public void DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh()
	{
		// Arrange
		var date = new DateOnly(2026, 11, 8);

		// Act
		var forecast = new DailyForecast(
			date,
			new Temperature(2),
			new Temperature(9),
			new CloudCover(40),
			new WindSpeed(23.5),
			new WindSpeed(48),
			new UvIndex(3));

		// Assert
		Assert.AreEqual(23.5, forecast.WindPeak.KilometersPerHour);
		Assert.AreEqual(48, forecast.GustPeak.KilometersPerHour);
	}

	// EC-02b: UV index missing -> no recommendation
	[TestMethod]
	public void DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation()
	{
		// Arrange
		var date = new DateOnly(2026, 11, 8);

		// Act
		var forecast = new DailyForecast(
			date,
			new Temperature(2),
			new Temperature(9),
			new CloudCover(40),
			new WindSpeed(10),
			new WindSpeed(20),
			uvIndex: null);

		// Assert
		Assert.IsNull(forecast.UvIndex);
		Assert.IsNull(forecast.SunscreenRecommendation);
	}
}
