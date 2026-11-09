namespace BlazorMAS.Domain.WeatherForecasts;

public sealed class DailyForecast
{
    public DateOnly Date { get; }
    public Temperature MinTemperature { get; }
    public Temperature MaxTemperature { get; }
    public CloudCover CloudCover { get; }
    public WindSpeed WindPeak { get; }
    public WindSpeed GustPeak { get; }
    public UvIndex? UvIndex { get; }
    
    public SunscreenRecommendation? SunscreenRecommendation => SunscreenRecommendation.For(UvIndex);
    
    public DailyForecast(DateOnly date, Temperature minTemperature, Temperature maxTemperature,
        CloudCover cloudCover, WindSpeed windPeak, WindSpeed gustPeak, UvIndex? uvIndex)
    {
        Date = date;
        ArgumentNullException.ThrowIfNull(minTemperature);
        ArgumentNullException.ThrowIfNull(maxTemperature);
        ArgumentNullException.ThrowIfNull(cloudCover);
        ArgumentNullException.ThrowIfNull(windPeak);
        ArgumentNullException.ThrowIfNull(gustPeak);
        MinTemperature = minTemperature ?? throw new ArgumentNullException(nameof(minTemperature));
        MaxTemperature = maxTemperature ?? throw new ArgumentNullException(nameof(maxTemperature));
        CloudCover = cloudCover ?? throw new ArgumentNullException(nameof(cloudCover));
        WindPeak = windPeak ?? throw new ArgumentNullException(nameof(windPeak));
        GustPeak = gustPeak ?? throw new ArgumentNullException(nameof(gustPeak));
        UvIndex = uvIndex;
        
        // Validate temperature order
        if (MinTemperature.Celsius > MaxTemperature.Celsius)
        {
            throw new ArgumentException("Min temperature cannot be greater than max temperature.");
        }
    }
}