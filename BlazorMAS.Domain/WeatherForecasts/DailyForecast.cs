namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Forecast for one calendar day (UC-02): min/max temperature, cloud cover, wind peak,
/// gust peak and an optional UV index. Identity is the <see cref="Date"/>; the domain holds
/// no time zone logic — dates arrive in the Location's time zone (decision 4).
/// </summary>
public sealed class DailyForecast
{
    /// <summary>Calendar day this forecast belongs to (identity).</summary>
    public DateOnly Date { get; }

    /// <summary>Daily minimum temperature.</summary>
    public Temperature MinTemperature { get; }

    /// <summary>Daily maximum temperature.</summary>
    public Temperature MaxTemperature { get; }

    /// <summary>Daily cloud cover.</summary>
    public CloudCover CloudCover { get; }

    /// <summary>Daily wind speed peak in km/h.</summary>
    public WindSpeed WindPeak { get; }

    /// <summary>Daily gust peak in km/h.</summary>
    public WindSpeed GustPeak { get; }

    /// <summary>Daily maximum UV index, or <see langword="null"/> when the provider omits it (EC-02b).</summary>
    public UvIndex? UvIndex { get; }

    /// <summary>
    /// Sunscreen recommendation derived from <see cref="UvIndex"/> (decision 3).
    /// EC-02b: when <see cref="UvIndex"/> is <see langword="null"/>, there is no
    /// recommendation and the result is <see langword="null"/> — the UI renders
    /// "keine Angabe" instead (S08).
    /// </summary>
    public SunscreenRecommendation? SunscreenRecommendation => SunscreenRecommendation.For(UvIndex);

    /// <summary>
    /// Creates a validated <see cref="DailyForecast"/>.
    /// Decision 1: <see cref="MinTemperature"/> above <see cref="MaxTemperature"/> throws
    /// <see cref="ArgumentException"/>; null arguments (except <paramref name="uvIndex"/>)
    /// throw <see cref="ArgumentNullException"/>.
    /// </summary>
    /// <param name="date">The calendar day in the Location's time zone.</param>
    /// <param name="minTemperature">The daily minimum temperature.</param>
    /// <param name="maxTemperature">The daily maximum temperature.</param>
    /// <param name="cloudCover">The daily cloud cover.</param>
    /// <param name="windPeak">The daily wind speed peak.</param>
    /// <param name="gustPeak">The daily gust peak.</param>
    /// <param name="uvIndex">The daily maximum UV index, or <see langword="null"/> when unknown.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentException">The minimum temperature is above the maximum temperature.</exception>
    public DailyForecast(DateOnly date, Temperature minTemperature, Temperature maxTemperature,
        CloudCover cloudCover, WindSpeed windPeak, WindSpeed gustPeak, UvIndex? uvIndex)
    {
        ArgumentNullException.ThrowIfNull(minTemperature);
        ArgumentNullException.ThrowIfNull(maxTemperature);
        ArgumentNullException.ThrowIfNull(cloudCover);
        ArgumentNullException.ThrowIfNull(windPeak);
        ArgumentNullException.ThrowIfNull(gustPeak);

        // Decision 1: a day cannot have its minimum above its maximum.
        if (minTemperature.Celsius > maxTemperature.Celsius)
        {
            throw new ArgumentException(
                "The minimum temperature must not be above the maximum temperature.",
                nameof(minTemperature));
        }

        Date = date;
        MinTemperature = minTemperature;
        MaxTemperature = maxTemperature;
        CloudCover = cloudCover;
        WindPeak = windPeak;
        GustPeak = gustPeak;
        UvIndex = uvIndex;
    }
}
