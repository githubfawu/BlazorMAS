namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record CloudCover
{
    public int Percent { get; }
    
    public CloudCoverLevel Level
    {
        get
        {
            // TODO: UC-02; decision 2
            // Map percent to CloudCoverLevel based on the specified ranges
            if (Percent >= 0 && Percent <= 20)
            {
                return CloudCoverLevel.Clear;
            }
            else if (Percent >= 21 && Percent <= 50)
            {
                return CloudCoverLevel.Fair;
            }
            else if (Percent >= 51 && Percent <= 80)
            {
                return CloudCoverLevel.Cloudy;
            }
            else
            {
                return CloudCoverLevel.Overcast;
            }
        }
    }
    
    public CloudCover(int percent)
    {
        // TODO: decision 1
        // Validate that percent is within the valid range (0-100)
        if (percent < 0 || percent > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percent), "Cloud cover percent must be between 0 and 100.");
        }
        
        Percent = percent;
    }
}