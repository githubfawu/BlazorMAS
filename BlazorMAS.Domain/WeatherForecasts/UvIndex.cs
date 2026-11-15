namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Daily maximum UV index (non-negative number). An unknown UV index is represented
/// by a <see langword="null"/> <see cref="UvIndex"/>.
/// </summary>
public sealed record UvIndex
{
    /// <summary>The UV index value (finite, non-negative).</summary>
    public double Value { get; }

    /// <summary>
    /// The WHO risk category for this index. The value is rounded (midpoint away from
    /// zero) before classification (UC-04, EC-04a).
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
    /// Creates a UV index from a provider value.
    /// </summary>
    /// <param name="value">The UV index; must be finite and non-negative.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="value"/> is negative, <see cref="double.NaN"/>, or infinite (EC-04c).
    /// </exception>
    public UvIndex(double value)
    {
        if (value is < 0 or double.NaN or double.PositiveInfinity or double.NegativeInfinity)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "UV index must be a finite, non-negative number.");
        }

        Value = value;
    }
}
