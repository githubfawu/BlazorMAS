namespace BlazorMAS.Domain.WeatherForecasts;

using BlazorMAS.Domain.Locations;

public sealed class WeatherForecast
{
    public const int DAY_COUNT = 5;
    
    public Location Location { get; }
    public CurrentConditions CurrentConditions { get; }
    public IReadOnlyList<DailyForecast> DailyForecasts { get; }
    
    public WeatherForecast(Location location, CurrentConditions currentConditions, IReadOnlyList<DailyForecast> dailyForecasts)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(currentConditions);
        ArgumentNullException.ThrowIfNull(dailyForecasts);
        
        if (dailyForecasts.Count != DAY_COUNT)
        {
            throw new ArgumentException("Daily forecasts count must be exactly 5.");
        }
        
        // Validate consecutive ascending dates
        for (int i = 1; i < dailyForecasts.Count; i++)
        {
            if (dailyForecasts[i].Date.DayNumber != dailyForecasts[i - 1].Date.DayNumber + 1)
            {
                throw new ArgumentException("Daily forecasts must have consecutive ascending dates.");
            }
        }
        
        Location = location;
        CurrentConditions = currentConditions;
        DailyForecasts = Array.AsReadOnly(dailyForecasts.ToArray());
    }
}