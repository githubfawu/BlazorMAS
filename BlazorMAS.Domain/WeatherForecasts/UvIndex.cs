namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record UvIndex
{
    public double Value { get; }
    
    public UvRiskLevel RiskLevel
    {
        get
        {
            // TODO: UC-04, EC-04a; decision 1
            // Round the value using MidpointRounding.AwayFromZero
            double roundedValue = Math.Round(Value, MidpointRounding.AwayFromZero);
            
            if (roundedValue >= 0 && roundedValue <= 2)
            {
                return UvRiskLevel.Low;
            }
            else if (roundedValue >= 3 && roundedValue <= 5)
            {
                return UvRiskLevel.Moderate;
            }
            else if (roundedValue >= 6 && roundedValue <= 7)
            {
                return UvRiskLevel.High;
            }
            else if (roundedValue >= 8 && roundedValue <= 10)
            {
                return UvRiskLevel.VeryHigh;
            }
            else
            {
                return UvRiskLevel.Extreme;
            }
        }
    }
    
    public UvIndex(double value)
    {
        // TODO: EC-04c; decision 2
        // Validate that the value is not negative, NaN, or infinity
        if (value < 0 || double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), "UV index must be a non-negative, finite number.");
        }
        
        Value = value;
    }
}