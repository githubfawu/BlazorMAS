namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Daily maximum UV index (UC-04). A non-negative, finite number; an unknown index is
/// represented by a <c>null</c> <see cref="UvIndex"/> (decision 3).
/// </summary>
public sealed record UvIndex
{
    /// <summary>The UV index value (non-negative and finite).</summary>
    public double Value { get; }

    /// <summary>
    /// WHO risk category of this index (UC-04 / EC-04a). The value is rounded first
    /// (decision 1), so an upper-class boundary belongs to the higher level.
    /// </summary>
    public UvRiskLevel RiskLevel
    {
        get
        {
            var rounded = Math.Round(Value, MidpointRounding.AwayFromZero);
            return rounded switch
            {
                <= 2 => UvRiskLevel.Low,
                <= 5 => UvRiskLevel.Moderate,
                <= 7 => UvRiskLevel.High,
                <= 10 => UvRiskLevel.VeryHigh,
                _ => UvRiskLevel.Extreme
            };
        }
    }

    /// <summary>
    /// Creates a <see cref="UvIndex"/> from a provider value.
    /// </summary>
    /// <param name="value">The daily maximum UV index (non-negative and finite).</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="value"/> is negative, <see cref="double.NaN"/> or infinite (EC-04c).
    /// </exception>
    public UvIndex(double value)
    {
        if (value < 0 || !double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "UV index must be a non-negative finite number.");
        }

        Value = value;
    }
}
