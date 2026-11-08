namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record UvIndex
{
    public double Value { get; }
    
    public UvRiskLevel RiskLevel => Math.Round(Value, MidpointRounding.AwayFromZero) switch
    {
        >= 11 => UvRiskLevel.Extreme,
        >= 8 => UvRiskLevel.VeryHigh,
        >= 6 => UvRiskLevel.High,
        >= 3 => UvRiskLevel.Moderate,
        _ => UvRiskLevel.Low
    };
    
    public UvIndex(double value)
    {
        if (value < 0 || double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), "UV index cannot be negative, NaN, or infinity.");
        }
        
        Value = value;
    }
}