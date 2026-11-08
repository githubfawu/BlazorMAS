namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>Forecast for one calendar day; identity is the <see cref="Date"/>.</summary>
public sealed class DailyForecast
{
    public DateOnly Date { get; }
    public Temperature MinTemperature { get; }
    public Temperature MaxTemperature { get; }
    public CloudCover CloudCover { get; }
    public WindSpeed WindPeak { get; }
    public WindSpeed GustPeak { get; }
    public UvIndex? UvIndex { get; }

    /// <summary><c>null</c> when the UV index is unknown.</summary>
    public SunscreenRecommendation? SunscreenRecommendation => SunscreenRecommendation.For(UvIndex);

    /// <exception cref="ArgumentNullException">A required argument is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">The minimum temperature exceeds the maximum temperature.</exception>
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
            throw new ArgumentException("Minimum temperature must not exceed maximum temperature.", nameof(minTemperature));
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
