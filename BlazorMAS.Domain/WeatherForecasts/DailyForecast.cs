namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Forecast for one calendar day (UC-02): min/max temperature, cloud cover, wind peak,
/// gust peak and UV index. Identity is the <see cref="Date"/> (decision 1).
/// </summary>
public sealed class DailyForecast
{
    /// <summary>The calendar day of this forecast (identity).</summary>
    public DateOnly Date { get; }

    /// <summary>The minimum temperature of the day.</summary>
    public Temperature MinTemperature { get; }

    /// <summary>The maximum temperature of the day.</summary>
    public Temperature MaxTemperature { get; }

    /// <summary>The cloud cover of the day.</summary>
    public CloudCover CloudCover { get; }

    /// <summary>The wind peak of the day in km/h.</summary>
    public WindSpeed WindPeak { get; }

    /// <summary>The gust peak of the day in km/h.</summary>
    public WindSpeed GustPeak { get; }

    /// <summary>The daily maximum UV index, or <c>null</c> when unknown (EC-02b).</summary>
    public UvIndex? UvIndex { get; }

    /// <summary>
    /// The sunscreen recommendation derived from <see cref="UvIndex"/>, or <c>null</c> when
    /// the UV index is unknown (EC-02b, decision 3).
    /// </summary>
    public SunscreenRecommendation? SunscreenRecommendation => SunscreenRecommendation.For(UvIndex);

    /// <summary>
    /// Creates a <see cref="DailyForecast"/>.
    /// </summary>
    /// <param name="date">The calendar day of the forecast.</param>
    /// <param name="minTemperature">The minimum temperature of the day.</param>
    /// <param name="maxTemperature">The maximum temperature of the day.</param>
    /// <param name="cloudCover">The cloud cover of the day.</param>
    /// <param name="windPeak">The wind peak of the day in km/h.</param>
    /// <param name="gustPeak">The gust peak of the day in km/h.</param>
    /// <param name="uvIndex">The daily maximum UV index, or <c>null</c> when unknown.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="minTemperature"/>, <paramref name="maxTemperature"/>,
    /// <paramref name="cloudCover"/>, <paramref name="windPeak"/> or
    /// <paramref name="gustPeak"/> is <c>null</c> (decision 1).
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="minTemperature"/> is greater than <paramref name="maxTemperature"/>
    /// (decision 1).
    /// </exception>
    public DailyForecast(DateOnly date, Temperature minTemperature, Temperature maxTemperature,
        CloudCover cloudCover, WindSpeed windPeak, WindSpeed gustPeak, UvIndex? uvIndex)
    {
        ArgumentNullException.ThrowIfNull(minTemperature);
        ArgumentNullException.ThrowIfNull(maxTemperature);
        ArgumentNullException.ThrowIfNull(cloudCover);
        ArgumentNullException.ThrowIfNull(windPeak);
        ArgumentNullException.ThrowIfNull(gustPeak);

        if (minTemperature.Celsius > maxTemperature.Celsius)
        {
            throw new ArgumentException("Minimum temperature must not be greater than maximum temperature.", nameof(minTemperature));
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
