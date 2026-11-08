namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record SunscreenRecommendation
{
    public string Text { get; }
    
    private SunscreenRecommendation(string text) => Text = text;
    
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
            _ => throw new InvalidOperationException("Unexpected UV risk level.")
        };
    }
}