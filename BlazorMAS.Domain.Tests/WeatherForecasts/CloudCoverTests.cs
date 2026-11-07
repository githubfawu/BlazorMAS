using BlazorMAS.Domain.WeatherForecasts;

namespace BlazorMAS.Domain.Tests.WeatherForecasts;

/// <summary>
/// UC-02 ViewForecast (part 1: value objects) against <see cref="CloudCover"/>,
/// <see cref="CloudCoverLevel"/>, <see cref="WindSpeed"/> and <see cref="Temperature"/>.
/// Icon and German label of <see cref="CloudCoverLevel"/> are UI concerns (S07) and are not tested here.
/// </summary>
[TestClass]
public sealed class CloudCoverTests
{
    /// <summary>
    /// UC-02: the cloud cover percentage of a forecast value maps to the expected
    /// <see cref="CloudCoverLevel"/>. Decision 2 / Decision 5: one row per class boundary
    /// (0, 20, 21, 50, 51, 80, 81, 100); a value exactly at a boundary belongs to the lower band.
    /// </summary>
    [TestMethod]
    [DataRow(0, CloudCoverLevel.Clear)]
    [DataRow(20, CloudCoverLevel.Clear)]
    [DataRow(21, CloudCoverLevel.Fair)]
    [DataRow(50, CloudCoverLevel.Fair)]
    [DataRow(51, CloudCoverLevel.Cloudy)]
    [DataRow(80, CloudCoverLevel.Cloudy)]
    [DataRow(81, CloudCoverLevel.Overcast)]
    [DataRow(100, CloudCoverLevel.Overcast)]
    public void CloudCoverLevel_UC02_FromPercent_MapsToExpectedLevel(int percent, CloudCoverLevel expectedLevel)
    {
        // Arrange
        var cloudCover = new CloudCover(percent);

        // Act
        var actualLevel = cloudCover.Level;

        // Assert
        Assert.AreEqual(expectedLevel, actualLevel);
    }

    /// <summary>
    /// UC-02: a cloud cover percentage outside 0–100 is rejected. Decision 1:
    /// <see cref="CloudCover.Percent"/> is an <see cref="int"/> and only 0–100 is accepted
    /// (Infrastructure rounds provider decimals before construction, S06).
    /// </summary>
    [TestMethod]
    [DataRow(-1)]
    [DataRow(-100)]
    [DataRow(101)]
    [DataRow(1000)]
    public void CloudCover_UC02_Constructor_WithPercentOutsideRange_ThrowsArgumentOutOfRangeException(int percent)
    {
        // Arrange & Act & Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CloudCover(percent));
    }

    /// <summary>
    /// UC-02: a wind speed used for the daily wind peak / gust peak keeps the validated value.
    /// Decision 3: zero and fractional km/h are valid, so the value is stored unchanged.
    /// </summary>
    [TestMethod]
    [DataRow(0.0)]
    [DataRow(12.5)]
    [DataRow(180.0)]
    public void WindSpeed_UC02_Constructor_WithNonNegativeValue_StoresKilometersPerHour(double kilometersPerHour)
    {
        // Arrange & Act
        var windSpeed = new WindSpeed(kilometersPerHour);

        // Assert
        Assert.AreEqual(kilometersPerHour, windSpeed.KilometersPerHour);
    }

    /// <summary>
    /// UC-02: a wind speed that is negative or <see cref="double.NaN"/> is rejected
    /// (Decision 3).
    /// </summary>
    [TestMethod]
    [DataRow(-0.1)]
    [DataRow(-12.0)]
    [DataRow(double.NaN)]
    public void WindSpeed_UC02_Constructor_WithNegativeOrNaNValue_ThrowsArgumentOutOfRangeException(double kilometersPerHour)
    {
        // Arrange & Act & Assert
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new WindSpeed(kilometersPerHour));
    }

    /// <summary>
    /// UC-02: a temperature is a complete record without a range check (Decision 4), so any
    /// finite value — including negative temperatures — is accepted as-is.
    /// </summary>
    [TestMethod]
    [DataRow(-27.3)]
    [DataRow(0.0)]
    [DataRow(38.4)]
    public void Temperature_UC02_Constructor_WithAnyFiniteValue_AcceptsCelsius(double celsius)
    {
        // Arrange & Act
        var temperature = new Temperature(celsius);

        // Assert
        Assert.AreEqual(celsius, temperature.Celsius);
    }
}
