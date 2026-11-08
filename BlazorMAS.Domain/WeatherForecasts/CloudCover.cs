namespace BlazorMAS.Domain.WeatherForecasts;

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
    
    public CloudCover(int percent)
    {
        if (percent < 0 || percent > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Cloud cover percentage must be between 0 and 100.");
        }
        
        Percent = percent;
    }
}