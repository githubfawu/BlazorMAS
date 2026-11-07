using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

/// <summary>
/// UC-02 ViewForecast (part 2: aggregate entity) against <see cref="DailyForecast"/>.
/// EC-02b here means <see cref="DailyForecast.SunscreenRecommendation"/> is
/// <see langword="null"/> when <see cref="DailyForecast.UvIndex"/> is
/// <see langword="null"/> — the text "keine Angabe" is rendered in S08.
/// </summary>
[TestClass]
public sealed class DailyForecastTests
{
    private static readonly DateOnly TestDate = new(2026, 11, 7);

    /// <summary>
    /// Builds a valid <see cref="DailyForecast"/>; only the UV index varies per test.
    /// </summary>
    private static DailyForecast CreateDay(UvIndex? uvIndex) =>
        new(TestDate, new Temperature(8.5), new Temperature(14.2), new CloudCover(35),
            new WindSpeed(23.4), new WindSpeed(47.8), uvIndex);

    /// <summary>
    /// UC-02 step 2: a day card shows the wind peak and the gust peak in km/h, so the
    /// <see cref="DailyForecast"/> entity exposes both <see cref="WindSpeed"/> values unchanged.
    /// </summary>
    [TestMethod]
    public void DailyForecast_UC02_ProvidesWindPeakAndGustPeakInKmh()
    {
        // Arrange
        var windPeak = new WindSpeed(23.4);
        var gustPeak = new WindSpeed(47.8);

        // Act
        var day = new DailyForecast(TestDate, new Temperature(8.5), new Temperature(14.2),
            new CloudCover(35), windPeak, gustPeak, new UvIndex(2.1));

        // Assert
        Assert.AreEqual(23.4, day.WindPeak.KilometersPerHour);
        Assert.AreEqual(47.8, day.GustPeak.KilometersPerHour);
    }

    /// <summary>
    /// EC-02b: the provider response has no UV index, so the day carries no UV index and no
    /// sunscreen recommendation (decision 3 delegates to <see cref="SunscreenRecommendation.For"/>).
    /// </summary>
    [TestMethod]
    public void DailyForecast_EC02b_WhenUvIndexMissing_ShowsNoDataInsteadOfRecommendation()
    {
        // Arrange — the missing UV index arrives as null (S06 maps provider gaps to null).
        var day = CreateDay(uvIndex: null);

        // Act
        var recommendation = day.SunscreenRecommendation;

        // Assert
        Assert.IsNull(day.UvIndex);
        Assert.IsNull(recommendation);
    }
}
