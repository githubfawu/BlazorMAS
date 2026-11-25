namespace BlazorMAS.Weather;

/// <summary>
/// Stärke der Sonnenschutz-Empfehlung, abgeleitet aus dem UV-Index (UC-04, decision 1). Die Stufen
/// entsprechen den Bändern der WHO/EC-Klassifikation 0–2 / 3–5 / 6–7 / 8–10 / 11+;
/// <see cref="None"/> ist ein reserviertes Mitglied und wird von
/// <see cref="SunProtectionAdvice.Derive"/> nicht vergeben.
/// </summary>
public enum SunProtectionLevel
{
    /// <summary>Reserviertes Mitglied — wird von <see cref="SunProtectionAdvice.Derive"/> nicht vergeben.</summary>
    None,

    /// <summary>UV-Index 0–2 — Klassifikation "niedrig".</summary>
    Low,

    /// <summary>UV-Index 3–5 — Klassifikation "mittel".</summary>
    Moderate,

    /// <summary>UV-Index 6–7 — Klassifikation "hoch".</summary>
    High,

    /// <summary>UV-Index 8–10 — Klassifikation "sehr hoch".</summary>
    VeryHigh,

    /// <summary>UV-Index 11+ — Klassifikation "extrem".</summary>
    Extreme,
}

/// <summary>
/// Sonnencreme-Empfehlung für einen Tag (UC-04): Schutzstufe plus deutscher Hinweistext.
/// Entsteht ausschließlich über <see cref="Derive"/>; die Tageskarte rendert Stufe und Text in S05.
/// </summary>
public sealed record SunProtectionAdvice(SunProtectionLevel Level, string Text)
{
    // Deutsche Empfehlungstexte pro Stufe (decision 4), exakt aus der UC-04-Klassifikationstabelle.
    private const string TEXT_LOW = "keine Sonnencreme nötig";
    private const string TEXT_MODERATE = "SPF 30, tagsüber eincremen";
    private const string TEXT_HIGH = "SPF 30+, Mittagssonne meiden";
    private const string TEXT_VERY_HIGH = "SPF 50+, Hut & Schatten";
    private const string TEXT_EXTREME = "SPF 50+ zwingend, pralle Sonne meiden";

    /// <summary>
    /// Maximaler UV-Index → <see cref="SunProtectionAdvice"/> (UC-04, decisions 1–3).
    /// Fehlende UV-Daten ergeben <see langword="null"/> (decision 2); <see cref="double.NaN"/> wird
    /// wie fehlende Daten behandelt und ergibt ebenfalls <see langword="null"/> (R2-11). Negative
    /// Werte werden wie 0 behandelt und ergeben <see cref="SunProtectionLevel.Low"/> (decision 3).
    /// Zwischenliegende Werte (z. B. 2.5) werden über
    /// <see cref="Math.Ceiling(double)"/> auf die nächsthöhere Stufe aufgerundet; die
    /// Bandgrenzen 2/3, 5/6, 7/8 und 10/11 sind ganzzahlig inclusive (decision 1).
    /// </summary>
    /// <param name="uvIndexMax">Maximaler UV-Index des Tages, <see langword="null"/> bei fehlenden Daten.</param>
    public static SunProtectionAdvice? Derive(double? uvIndexMax)
    {
        if (uvIndexMax is null || double.IsNaN(uvIndexMax.Value))
        {
            return null; // decision 2 / R2-11 — UI zeigt dann "k/A" ohne Empfehlung
        }

        var level = LevelFor(Math.Max(0d, Math.Ceiling(uvIndexMax.Value))); // decision 3
        return new SunProtectionAdvice(level, TextFor(level));
    }

    /// <summary>UV-Index (aufgerundet, min. 0) → Schutzstufe gemäß UC-04-Tabelle (decision 1).</summary>
    private static SunProtectionLevel LevelFor(double uvIndex) => uvIndex switch
    {
        <= 2 => SunProtectionLevel.Low, // 0–2 — UC-04 klassifiziert "niedrig"
        <= 5 => SunProtectionLevel.Moderate, // 3–5 — "mittel"
        <= 7 => SunProtectionLevel.High, // 6–7 — "hoch"
        <= 10 => SunProtectionLevel.VeryHigh, // 8–10 — "sehr hoch"
        _ => SunProtectionLevel.Extreme, // 11+ — "extrem"
    };

    /// <summary>Deutscher Hinweistext zur Stufe (decision 4); <see cref="SunProtectionLevel.None"/> ist reserviert und hat keinen Text.</summary>
    private static string TextFor(SunProtectionLevel level) => level switch
    {
        SunProtectionLevel.Low => TEXT_LOW,
        SunProtectionLevel.Moderate => TEXT_MODERATE,
        SunProtectionLevel.High => TEXT_HIGH,
        SunProtectionLevel.VeryHigh => TEXT_VERY_HIGH,
        SunProtectionLevel.Extreme => TEXT_EXTREME,
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, "Unbekannte Sonnenschutzstufe."),
    };
}
