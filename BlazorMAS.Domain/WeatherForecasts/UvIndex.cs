namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>Daily maximum UV index (non-negative, finite).</summary>
public sealed record UvIndex
{
    public double Value { get; }

    /// <summary>WHO category of the value rounded to a whole number.</summary>
    public UvRiskLevel RiskLevel => Math.Round(Value, MidpointRounding.AwayFromZero) switch
    {
        <= 2 => UvRiskLevel.Low,
        <= 5 => UvRiskLevel.Moderate,
        <= 7 => UvRiskLevel.High,
        <= 10 => UvRiskLevel.VeryHigh,
        _ => UvRiskLevel.Extreme
    };

    /// <exception cref="ArgumentOutOfRangeException">The value is negative, NaN or infinite.</exception>
    public UvIndex(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "UV index must be a non-negative finite number.");
        }

        Value = value;
    }
}
