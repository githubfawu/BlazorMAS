namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// German sun-protection advice (including a sun protection factor hint) derived from a
/// <see cref="UvRiskLevel"/> (UC-04). The texts are fixed per decision 4.
/// </summary>
public sealed record SunscreenRecommendation
{
    /// <summary>The German advice text for the risk level.</summary>
    public string Text { get; }

    private SunscreenRecommendation(string text) => Text = text;

    /// <summary>
    /// Returns the <see cref="SunscreenRecommendation"/> matching the risk level of the given
    /// UV index (UC-04). EC-04b / decision 3: when the UV index is unknown
    /// (<paramref name="uvIndex"/> is <see langword="null"/>), there is no recommendation
    /// and the result is <see langword="null"/>.
    /// </summary>
    /// <param name="uvIndex">The daily UV index, or <see langword="null"/> when unknown.</param>
    /// <returns>The matching recommendation, or <see langword="null"/> for an unknown UV index.</returns>
    public static SunscreenRecommendation? For(UvIndex? uvIndex)
    {
        // EC-04b: unknown UV index — no recommendation.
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
            _ => throw new ArgumentOutOfRangeException(nameof(uvIndex), uvIndex.RiskLevel, "Unknown UV risk level."),
        };
    }
}
