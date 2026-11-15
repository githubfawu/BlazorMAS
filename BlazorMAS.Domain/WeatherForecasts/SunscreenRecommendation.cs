namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// German advice text (incl. sun protection factor hint) derived from a
/// <see cref="UvRiskLevel"/>.
/// </summary>
public sealed record SunscreenRecommendation
{
    /// <summary>The German recommendation text.</summary>
    public string Text { get; }

    private SunscreenRecommendation(string text) => Text = text;

    /// <summary>
    /// Returns the recommendation for a UV index, or <see langword="null"/> when the
    /// index is unknown (UC-04, EC-04b).
    /// </summary>
    /// <param name="uvIndex">The UV index, or <see langword="null"/> when unknown.</param>
    /// <returns>The matching German recommendation, or <see langword="null"/>.</returns>
    public static SunscreenRecommendation? For(UvIndex? uvIndex)
    {
        if (uvIndex is null)
        {
            return null;
        }

        return uvIndex.RiskLevel switch
        {
            UvRiskLevel.Low => new SunscreenRecommendation("Kein Sonnenschutz erforderlich."),
            UvRiskLevel.Moderate => new SunscreenRecommendation("Sonnenschutz mit LSF 15–30 empfohlen."),
            UvRiskLevel.High => new SunscreenRecommendation("LSF 30–50 verwenden, mittags Schatten suchen."),
            UvRiskLevel.VeryHigh => new SunscreenRecommendation("LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken."),
            UvRiskLevel.Extreme => new SunscreenRecommendation("LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz."),
            _ => throw new ArgumentOutOfRangeException(nameof(uvIndex), uvIndex.RiskLevel, "Unexpected UV risk level.")
        };
    }
}
