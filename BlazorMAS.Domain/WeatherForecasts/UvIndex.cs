namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Daily maximum UV index (non-negative number); unknown UV index is represented by a
/// <see langword="null"/> reference rather than a sentinel value (decision 3).
/// </summary>
public sealed record UvIndex
{
    /// <summary>The UV index value as reported by the provider.</summary>
    public double Value { get; }

    /// <summary>
    /// WHO risk category of this UV index (UC-04). Decision 1: provider values are decimals
    /// (e.g. 2.6), so the rounded value (away from zero) is classified — the same value that
    /// is displayed. EC-04a: a value exactly at a boundary belongs to the higher level
    /// (3 = Moderate, 6 = High, 8 = VeryHigh, 11 = Extreme).
    /// </summary>
    public UvRiskLevel RiskLevel => Math.Round(Value, MidpointRounding.AwayFromZero) switch
    {
        < 3 => UvRiskLevel.Low,
        < 6 => UvRiskLevel.Moderate,
        < 8 => UvRiskLevel.High,
        < 11 => UvRiskLevel.VeryHigh,
        _ => UvRiskLevel.Extreme,
    };

    /// <summary>
    /// Creates a validated <see cref="UvIndex"/>.
    /// EC-04c / decision 2: a negative, <see cref="double.NaN"/> or infinite value throws
    /// <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    /// <param name="value">The non-negative, finite UV index value.</param>
    /// <exception cref="ArgumentOutOfRangeException">The value is negative, NaN or infinite.</exception>
    public UvIndex(double value)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "The UV index must be a non-negative, finite number.");
        }

        Value = value;
    }
}
