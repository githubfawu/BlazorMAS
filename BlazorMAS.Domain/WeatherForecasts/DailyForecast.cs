namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Forecast for one calendar day: min/max temperature, cloud cover, wind peak,
/// gust peak, and UV index (UC-02). Identity is <see cref="Date"/>.
/// </summary>
public sealed class DailyForecast
{
    /// <summary>The calendar day this forecast applies to.</summary>
    public DateOnly Date { get; }

    /// <summary>The minimum temperature for the day.</summary>
    public Temperature MinTemperature { get; }

    /// <summary>The maximum temperature for the day.</summary>
    public Temperature MaxTemperature { get; }

    /// <summary>The cloud cover for the day.</summary>
    public CloudCover CloudCover { get; }

    /// <summary>The peak wind speed for the day in km/h.</summary>
    public WindSpeed WindPeak { get; }

    /// <summary>The peak gust speed for the day in km/h.</summary>
    public WindSpeed GustPeak { get; }

    /// <summary>The daily maximum UV index; <see langword="null"/> when unknown (EC-02b).</summary>
    public UvIndex? UvIndex { get; }

    /// <summary>
    /// The sunscreen recommendation derived from <see cref="UvIndex"/>;
    /// <see langword="null"/> when the UV index is unknown (EC-02b).
    /// </summary>
    public SunscreenRecommendation? SunscreenRecommendation => SunscreenRecommendation.For(UvIndex);

    /// <summary>
    /// Creates a daily forecast, validating all invariants.
    /// </summary>
    /// <param name="date">The calendar day.</param>
    /// <param name="minTemperature">The minimum temperature; must not be <see langword="null"/>.</param>
    /// <param name="maxTemperature">The maximum temperature; must not be <see langword="null"/>.</param>
    /// <param name="cloudCover">The cloud cover; must not be <see langword="null"/>.</param>
    /// <param name="windPeak">The peak wind speed; must not be <see langword="null"/>.</param>
    /// <param name="gustPeak">The peak gust speed; must not be <see langword="null"/>.</param>
    /// <param name="uvIndex">The daily maximum UV index; may be <see langword="null"/> when unknown.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="minTemperature"/>, <paramref name="maxTemperature"/>,
    /// <paramref name="cloudCover"/>, <paramref name="windPeak"/>, or
    /// <paramref name="gustPeak"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="minTemperature"/> exceeds <paramref name="maxTemperature"/>.
    /// </exception>
    public DailyForecast(DateOnly date, Temperature minTemperature, Temperature maxTemperature,
        CloudCover cloudCover, WindSpeed windPeak, WindSpeed gustPeak, UvIndex? uvIndex)
    {
        Date = date;
        MinTemperature = minTemperature is null
            ? throw new ArgumentNullException(nameof(minTemperature))
            : minTemperature;
        MaxTemperature = maxTemperature is null
            ? throw new ArgumentNullException(nameof(maxTemperature))
            : maxTemperature;
        CloudCover = cloudCover is null
            ? throw new ArgumentNullException(nameof(cloudCover))
            : cloudCover;
        WindPeak = windPeak is null
            ? throw new ArgumentNullException(nameof(windPeak))
            : windPeak;
        GustPeak = gustPeak is null
            ? throw new ArgumentNullException(nameof(gustPeak))
            : gustPeak;
        UvIndex = uvIndex;

        if (MinTemperature.Celsius > MaxTemperature.Celsius)
        {
            throw new ArgumentException(
                "The minimum temperature must not exceed the maximum temperature.",
                nameof(minTemperature));
        }
    }
}
