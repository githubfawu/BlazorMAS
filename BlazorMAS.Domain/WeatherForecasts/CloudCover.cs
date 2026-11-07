namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Cloud cover in percent (0–100) mapped to a <see cref="CloudCoverLevel"/> (UC-02).
/// </summary>
public sealed record CloudCover
{
    /// <summary>The cloud cover as an integer percentage.</summary>
    public int Percent { get; }

    /// <summary>
    /// Cloud cover category of <see cref="Percent"/> (UC-02). Decision 2:
    /// 0–20 Clear, 21–50 Fair, 51–80 Cloudy, 81–100 Overcast — a value exactly at a
    /// boundary belongs to the lower band, matching the glossary ranges.
    /// </summary>
    public CloudCoverLevel Level => Percent switch
    {
        <= 20 => CloudCoverLevel.Clear,
        <= 50 => CloudCoverLevel.Fair,
        <= 80 => CloudCoverLevel.Cloudy,
        _ => CloudCoverLevel.Overcast,
    };

    /// <summary>
    /// Creates a validated <see cref="CloudCover"/>. Decision 1: <see cref="Percent"/> is an
    /// <see cref="int"/>; outside 0–100 throws <see cref="ArgumentOutOfRangeException"/>.
    /// Infrastructure rounds provider decimals before construction (S06).
    /// </summary>
    /// <param name="percent">The cloud cover percentage between 0 and 100.</param>
    /// <exception cref="ArgumentOutOfRangeException">The percent is outside 0–100.</exception>
    public CloudCover(int percent)
    {
        if (percent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), percent, "The cloud cover must be between 0 and 100 percent.");
        }

        Percent = percent;
    }
}
