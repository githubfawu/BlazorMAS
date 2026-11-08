namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>Cloud cover in percent (0–100).</summary>
public sealed record CloudCover
{
    public int Percent { get; }

    public CloudCoverLevel Level => Percent switch
    {
        <= 20 => CloudCoverLevel.Clear,
        <= 50 => CloudCoverLevel.Fair,
        <= 80 => CloudCoverLevel.Cloudy,
        _ => CloudCoverLevel.Overcast
    };

    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0–100.</exception>
    public CloudCover(int percent)
    {
        if (percent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), percent, "Cloud cover must be between 0 and 100 percent.");
        }

        Percent = percent;
    }
}
