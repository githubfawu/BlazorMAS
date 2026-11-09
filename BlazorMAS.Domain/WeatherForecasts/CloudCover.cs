namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Cloud cover in percent (UC-02), mapped to a <see cref="CloudCoverLevel"/>.
/// </summary>
public sealed record CloudCover
{
    /// <summary>The cloud cover in percent (0–100).</summary>
    public int Percent { get; }

    /// <summary>
    /// The level of this cloud cover (UC-02 / decision 2): 0–20 Clear, 21–50 Fair,
    /// 51–80 Cloudy, 81–100 Overcast.
    /// </summary>
    public CloudCoverLevel Level => Percent switch
    {
        <= 20 => CloudCoverLevel.Clear,
        <= 50 => CloudCoverLevel.Fair,
        <= 80 => CloudCoverLevel.Cloudy,
        _ => CloudCoverLevel.Overcast
    };

    /// <summary>
    /// Creates a <see cref="CloudCover"/> from a provider value.
    /// </summary>
    /// <param name="percent">The cloud cover in percent (0–100).</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="percent"/> is outside 0–100 (decision 1).
    /// </exception>
    public CloudCover(int percent)
    {
        if (percent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), percent, "Cloud cover must be between 0 and 100 percent.");
        }

        Percent = percent;
    }
}
