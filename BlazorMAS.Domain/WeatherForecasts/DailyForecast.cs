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
        ArgumentNullException.ThrowIfNull(minTemperature);
        ArgumentNullException.ThrowIfNull(maxTemperature);
        ArgumentNullException.ThrowIfNull(cloudCover);
        ArgumentNullException.ThrowIfNull(windPeak);
        ArgumentNullException.ThrowIfNull(gustPeak);
        
        if (minTemperature.Celsius > maxTemperature.Celsius)
        {
            throw new ArgumentException("Minimum temperature cannot be greater than maximum temperature.", nameof(minTemperature));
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