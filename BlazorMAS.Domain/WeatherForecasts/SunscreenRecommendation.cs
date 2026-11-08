namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>German sunscreen advice derived from a <see cref="UvRiskLevel"/>.</summary>
public sealed record SunscreenRecommendation
{
    public string Text { get; }

    private SunscreenRecommendation(string text) => Text = text;

    /// <summary>Returns the recommendation for the UV index; <c>null</c> when the UV index is unknown.</summary>
    public static SunscreenRecommendation? For(UvIndex? uvIndex) => uvIndex?.RiskLevel switch
    {
        null => null,
        UvRiskLevel.Low => new("Kein Sonnenschutz erforderlich."),
        UvRiskLevel.Moderate => new("Sonnenschutz mit LSF 15–30 empfohlen."),
        UvRiskLevel.High => new("LSF 30–50 verwenden, mittags Schatten suchen."),
        UvRiskLevel.VeryHigh => new("LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken."),
        UvRiskLevel.Extreme => new("LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz."),
        _ => null
    };
}
