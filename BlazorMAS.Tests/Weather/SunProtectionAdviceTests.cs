using BlazorMAS.Weather;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Tests.Weather;

/// <summary>
/// Tests für <see cref="SunProtectionAdvice.Derive"/> aus UC-04 (UV-Index → Schutzstufe + deutscher
/// Hinweistext), decisions 1–3 des Slices S04-sun-advice. Reine Domänenlogik — keine Test Doubles.
/// Die Stufengrenzen und Texte stammen exakt aus der WHO-Klassifikationstabelle in UC-04
/// (0–2 Low / 3–5 Moderate / 6–7 High / 8–10 VeryHigh / 11+ Extreme); <see cref="SunProtectionLevel.None"/>
/// ist reserviert und wird nie vergeben.
/// </summary>
[TestClass]
public sealed class SunProtectionAdviceTests
{
    // UC-04 Happy Path: UV-Index 5 (Band 3–5, Klassifikation "mittel") → SPF-30-Empfehlung.
    [TestMethod]
    public void SunProtectionAdvice_UC04_Derive_WithUvIndex5_ReturnsModerateAdvice()
    {
        // Act
        var advice = SunProtectionAdvice.Derive(5d);

        // Assert
        Assert.IsNotNull(advice);
        Assert.AreEqual(SunProtectionLevel.Moderate, advice.Level);
        Assert.AreEqual("SPF 30, tagsüber eincremen", advice.Text);
    }

    // UC-04 (decision 1): Bandgrenzen 0–2 / 3–5 / 6–7 / 8–10 / 11+ sind ganzzahlig inclusive;
    // negative UV-Werte werden wie 0 behandelt (decision 3).
    [DataTestMethod]
    [DataRow(-5d, SunProtectionLevel.Low, "keine Sonnencreme nötig")]
    [DataRow(-1d, SunProtectionLevel.Low, "keine Sonnencreme nötig")]
    [DataRow(0d, SunProtectionLevel.Low, "keine Sonnencreme nötig")]
    [DataRow(2d, SunProtectionLevel.Low, "keine Sonnencreme nötig")]
    [DataRow(3d, SunProtectionLevel.Moderate, "SPF 30, tagsüber eincremen")]
    [DataRow(5d, SunProtectionLevel.Moderate, "SPF 30, tagsüber eincremen")]
    [DataRow(6d, SunProtectionLevel.High, "SPF 30+, Mittagssonne meiden")]
    [DataRow(7d, SunProtectionLevel.High, "SPF 30+, Mittagssonne meiden")]
    [DataRow(8d, SunProtectionLevel.VeryHigh, "SPF 50+, Hut & Schatten")]
    [DataRow(10d, SunProtectionLevel.VeryHigh, "SPF 50+, Hut & Schatten")]
    [DataRow(11d, SunProtectionLevel.Extreme, "SPF 50+ zwingend, pralle Sonne meiden")]
    public void SunProtectionAdvice_UC04_Derive_WithUvIndexBoundary_ReturnsExpectedLevel(
        double uvIndexMax, SunProtectionLevel expectedLevel, string expectedText)
    {
        // Act
        var advice = SunProtectionAdvice.Derive(uvIndexMax);

        // Assert
        Assert.IsNotNull(advice);
        Assert.AreEqual(expectedLevel, advice.Level);
        Assert.AreEqual(expectedText, advice.Text);
    }

    // UC-04 (decision 1): zwischenliegende Werte werden über Math.Ceiling auf die nächsthöhere
    // Stufe aufgerundet — 2.5 verhält sich wie 3, 5.5 wie 6 usw.
    [DataTestMethod]
    [DataRow(2.5d, SunProtectionLevel.Moderate)]
    [DataRow(5.5d, SunProtectionLevel.High)]
    [DataRow(7.5d, SunProtectionLevel.VeryHigh)]
    [DataRow(10.5d, SunProtectionLevel.Extreme)]
    public void SunProtectionAdvice_UC04_Derive_WithFractionalUvIndex_RoundsUpToNextLevel(
        double uvIndexMax, SunProtectionLevel expectedLevel)
    {
        // Act
        var advice = SunProtectionAdvice.Derive(uvIndexMax);

        // Assert
        Assert.IsNotNull(advice);
        Assert.AreEqual(expectedLevel, advice.Level);
    }

    // Decision 2: fehlende UV-Daten → null; die UI zeigt dann "k/A" ohne Empfehlung.
    [TestMethod]
    public void SunProtectionAdvice_UC04_Derive_WithNullUvIndex_ReturnsNull()
    {
        // Act
        var advice = SunProtectionAdvice.Derive(null);

        // Assert
        Assert.IsNull(advice);
    }

    // R2-11: NaN gilt wie fehlende UV-Daten → null. (Bewusst kein DataRow — double.NaN ist
    // kein Compile-time-Konstanten-Argument und kann nicht als Attribut-Argument verwendet werden.)
    [TestMethod]
    public void SunProtectionAdvice_UC04_Derive_WithNaN_ReturnsNull()
    {
        // Act
        var advice = SunProtectionAdvice.Derive(double.NaN);

        // Assert
        Assert.IsNull(advice);
    }
}
