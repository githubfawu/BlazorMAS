namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// German sun-protection advice (incl. sun protection factor hint) derived from a
/// <see cref="UvRiskLevel"/> (UC-04).
/// </summary>
public sealed record SunscreenRecommendation
{
    /// <summary>The German advice text.</summary>
    public string Text { get; }

    private SunscreenRecommendation(string text) => Text = text;

    /// <summary>
    /// Returns the recommendation for the given UV index, or <c>null</c> when the index is
    /// unknown (EC-04b).
    /// </summary>
    /// <param name="uvIndex">The UV index, or <c>null</c> when unknown.</param>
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
            _ => throw new ArgumentOutOfRangeException(nameof(uvIndex))
        };
    }
}
