using BlazorMAS.Weather;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Tests.Weather;

/// <summary>
/// Reiner Mapping-Test für <see cref="WeatherCondition"/> / <see cref="WeatherConditionInfo"/>
/// aus UC-02 (WMO-Code → Symbol/Text), decisions 2 und 3 des Slices S01-wx-model.
/// </summary>
[TestClass]
public sealed class WeatherConditionTests
{
    /// <summary>Alle in decision 2 definierten WMO-Codes mit ihrem erwarteten Member.</summary>
    private static readonly (int Code, WeatherCondition Expected)[] KnownCodes =
    [
        (0, WeatherCondition.ClearSky),
        (1, WeatherCondition.MainlyClear),
        (2, WeatherCondition.PartlyCloudy),
        (3, WeatherCondition.Overcast),
        (45, WeatherCondition.Fog),
        (48, WeatherCondition.RimeFog),
        (51, WeatherCondition.LightDrizzle),
        (53, WeatherCondition.Drizzle),
        (55, WeatherCondition.DenseDrizzle),
        (56, WeatherCondition.LightFreezingDrizzle),
        (57, WeatherCondition.DenseFreezingDrizzle),
        (61, WeatherCondition.LightRain),
        (63, WeatherCondition.Rain),
        (65, WeatherCondition.HeavyRain),
        (66, WeatherCondition.LightFreezingRain),
        (67, WeatherCondition.HeavyFreezingRain),
        (71, WeatherCondition.LightSnow),
        (73, WeatherCondition.Snow),
        (75, WeatherCondition.HeavySnow),
        (77, WeatherCondition.SnowGrains),
        (80, WeatherCondition.LightRainShowers),
        (81, WeatherCondition.RainShowers),
        (82, WeatherCondition.ViolentRainShowers),
        (85, WeatherCondition.LightSnowShowers),
        (86, WeatherCondition.HeavySnowShowers),
        (95, WeatherCondition.Thunderstorm),
        (96, WeatherCondition.ThunderstormWithSlightHail),
        (99, WeatherCondition.ThunderstormWithHeavyHail),
    ];

    // UC-02: jeder definierte WMO-Code wird auf seinen enum-Member abgebildet.
    [DataTestMethod]
    [DataRow(0, WeatherCondition.ClearSky)]
    [DataRow(1, WeatherCondition.MainlyClear)]
    [DataRow(2, WeatherCondition.PartlyCloudy)]
    [DataRow(3, WeatherCondition.Overcast)]
    [DataRow(45, WeatherCondition.Fog)]
    [DataRow(48, WeatherCondition.RimeFog)]
    [DataRow(51, WeatherCondition.LightDrizzle)]
    [DataRow(53, WeatherCondition.Drizzle)]
    [DataRow(55, WeatherCondition.DenseDrizzle)]
    [DataRow(56, WeatherCondition.LightFreezingDrizzle)]
    [DataRow(57, WeatherCondition.DenseFreezingDrizzle)]
    [DataRow(61, WeatherCondition.LightRain)]
    [DataRow(63, WeatherCondition.Rain)]
    [DataRow(65, WeatherCondition.HeavyRain)]
    [DataRow(66, WeatherCondition.LightFreezingRain)]
    [DataRow(67, WeatherCondition.HeavyFreezingRain)]
    [DataRow(71, WeatherCondition.LightSnow)]
    [DataRow(73, WeatherCondition.Snow)]
    [DataRow(75, WeatherCondition.HeavySnow)]
    [DataRow(77, WeatherCondition.SnowGrains)]
    [DataRow(80, WeatherCondition.LightRainShowers)]
    [DataRow(81, WeatherCondition.RainShowers)]
    [DataRow(82, WeatherCondition.ViolentRainShowers)]
    [DataRow(85, WeatherCondition.LightSnowShowers)]
    [DataRow(86, WeatherCondition.HeavySnowShowers)]
    [DataRow(95, WeatherCondition.Thunderstorm)]
    [DataRow(96, WeatherCondition.ThunderstormWithSlightHail)]
    [DataRow(99, WeatherCondition.ThunderstormWithHeavyHail)]
    public void WeatherCondition_UC02_FromWmoCode_WithKnownCode_ReturnsMappedCondition(
        int wmoCode, WeatherCondition expected)
    {
        // Act
        var actual = WeatherConditionInfo.FromWmoCode(wmoCode);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    // EC-02b (decision 2): Codes außerhalb der definierten Members → Unknown.
    [DataTestMethod]
    [DataRow(4)]
    [DataRow(100)]
    [DataRow(-5)]
    public void WeatherCondition_EC02b_FromWmoCode_WithUnknownCode_ReturnsUnknown(int wmoCode)
    {
        // Act
        var actual = WeatherConditionInfo.FromWmoCode(wmoCode);

        // Assert
        Assert.AreEqual(WeatherCondition.Unknown, actual);
    }

    // UC-02 (decision 3): jedes definierte Symbol ist ein Dateiname relativ zu WeatherIcons.BASE_URL,
    // ohne "svg/"-Präfix und ohne app-relativen führenden Slash.
    [TestMethod]
    public void WeatherCondition_UC02_SymbolPath_WithDefinedCondition_ReturnsCdnRelativePath()
    {
        // Arrange
        var defined = KnownCodes.Select(entry => entry.Expected).Distinct();

        foreach (var condition in defined)
        {
            // Act
            var path = condition.SymbolPath();

            // Assert
            Assert.IsFalse(string.IsNullOrWhiteSpace(path), $"{condition} hat kein Symbol.");
            Assert.IsFalse(path.StartsWith('/'), $"{condition}: Pfad '{path}' ist app-relativ, nicht CDN-relativ.");
            Assert.IsFalse(path.StartsWith("svg/", StringComparison.Ordinal), $"{condition}: Pfad '{path}' enthält das doppelte 'svg/'-Präfix.");
            Assert.IsTrue(path.EndsWith(".svg", StringComparison.Ordinal), $"{condition}: Pfad '{path}' ist kein SVG.");
        }
    }

    // UC-02 (decision 3): exemplarische Prüfung konkreter Icon-Dateinamen gegen das Icon-Set.
    [DataTestMethod]
    [DataRow(WeatherCondition.ClearSky, "weather-sunny.svg")]
    [DataRow(WeatherCondition.PartlyCloudy, "weather-partly-cloudy.svg")]
    [DataRow(WeatherCondition.Overcast, "weather-cloudy.svg")]
    [DataRow(WeatherCondition.Fog, "weather-fog.svg")]
    [DataRow(WeatherCondition.HeavyRain, "weather-pouring.svg")]
    [DataRow(WeatherCondition.HeavySnow, "weather-snowy-heavy.svg")]
    [DataRow(WeatherCondition.Thunderstorm, "weather-lightning.svg")]
    [DataRow(WeatherCondition.ThunderstormWithHeavyHail, "weather-lightning-rainy.svg")]
    public void WeatherCondition_UC02_SymbolPath_WithKnownConditions_ReturnsExpectedIconFile(
        WeatherCondition condition, string expectedPath)
    {
        // Act
        var path = condition.SymbolPath();

        // Assert
        Assert.AreEqual(expectedPath, path);
    }

    // EC-02b (decision 3): Unknown nutzt das lokale Fallback-Asset, app-relativ.
    [TestMethod]
    public void WeatherCondition_EC02b_SymbolPath_WhenUnknown_ReturnsLocalFallbackPath()
    {
        // Arrange
        const WeatherCondition condition = WeatherCondition.Unknown;

        // Act
        var path = condition.SymbolPath();

        // Assert
        Assert.AreEqual("/img/weather-unknown.svg", path);
        Assert.AreEqual(WeatherConditionInfo.FALLBACK_ICON_PATH, path);
    }

    // UC-02 (decision 2): jeder definierte Bewölkungsgrad hat einen deutschen Kurztext.
    [TestMethod]
    public void WeatherCondition_UC02_Description_WithDefinedCondition_ReturnsGermanText()
    {
        // Arrange
        var defined = KnownCodes.Select(entry => entry.Expected).Distinct();

        foreach (var condition in defined)
        {
            // Act
            var description = condition.Description();

            // Assert
            Assert.IsFalse(string.IsNullOrWhiteSpace(description), $"{condition} hat keinen Text.");
            Assert.AreNotEqual("unbekannt", description, $"{condition} fällt auf den Unknown-Text zurück.");
        }
    }

    // EC-02b (decision 2): Unknown ergibt den Text "unbekannt".
    [TestMethod]
    public void WeatherCondition_EC02b_Description_WhenUnknown_ReturnsUnbekannt()
    {
        // Arrange
        const WeatherCondition condition = WeatherCondition.Unknown;

        // Act
        var description = condition.Description();

        // Assert
        Assert.AreEqual("unbekannt", description);
    }
}
