using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Tests.Weather;

/// <summary>
/// Value-Equality-Test für <see cref="global::BlazorMAS.Weather.Location"/> (decision 4):
/// das Record dient in S04 als Cache-Key, daher müssen gleiche Werte gleich und
/// unterschiedliche Werte (z. B. PLZ) ungleich sein.
/// </summary>
[TestClass]
public sealed class LocationTests
{
    private static global::BlazorMAS.Weather.Location CreateBerlinMitte() => new()
    {
        Name = "Berlin",
        Region = "Berlin",
        Country = "Deutschland",
        PostalCode = "10178",
        Latitude = 52.52,
        Longitude = 13.405,
    };

    // UC-01 (decision 4): identische Werte sind gleich — Voraussetzung für den Cache-Key.
    [TestMethod]
    public void Location_UC01_Equals_WithIdenticalValues_ReturnsTrue()
    {
        // Arrange
        var left = CreateBerlinMitte();
        var right = CreateBerlinMitte();

        // Act
        var equal = left == right;

        // Assert
        Assert.IsTrue(equal);
        Assert.AreEqual(left.GetHashCode(), right.GetHashCode());
    }

    // UC-01 (decision 4): unterschiedliche PLZ bei sonst gleichen Werten → verschiedene Orte.
    [TestMethod]
    public void Location_UC01_Equals_WithDifferentPostalCode_ReturnsFalse()
    {
        // Arrange
        var berlinMitte = CreateBerlinMitte();
        var berlinCharlottenburg = berlinMitte with { PostalCode = "10585" };

        // Act
        var equal = berlinMitte == berlinCharlottenburg;

        // Assert
        Assert.IsFalse(equal);
    }
}
