namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record SunscreenRecommendation
{
    public string Text { get; }
    
    private SunscreenRecommendation(string text)
    {
        Text = text;
    }
    
    public static SunscreenRecommendation? For(UvIndex? uvIndex)
    {
        // TODO: UC-04, EC-04b; decisions 3-4
        if (uvIndex == null)
        {
            return null;
        }
        
        var riskLevel = uvIndex.RiskLevel;
        
        return riskLevel switch
        {
            UvRiskLevel.Low => new SunscreenRecommendation("Kein Sonnenschutz erforderlich."),
            UvRiskLevel.Moderate => new SunscreenRecommendation("Sonnenschutz mit LSF 15–30 empfohlen."),
            UvRiskLevel.High => new SunscreenRecommendation("LSF 30–50 verwenden, mittags Schatten suchen."),
            UvRiskLevel.VeryHigh => new SunscreenRecommendation("LSF 50+ verwenden, Mittagssonne meiden, Haut bedecken."),
            UvRiskLevel.Extreme => new SunscreenRecommendation("LSF 50+ verwenden, Aufenthalt im Freien vermeiden, vollständiger Schutz."),
            _ => throw new InvalidOperationException("Unknown UV risk level.")
        };
    }
}