using BlazorMAS.Domain.Locations;
using System.Collections.ObjectModel;

namespace BlazorMAS.Domain.WeatherForecasts;

public sealed class WeatherForecast
{
    public const int DAY_COUNT = 5;
    public Location Location { get; }
    public CurrentConditions CurrentConditions { get; }
    public IReadOnlyList<DailyForecast> DailyForecasts { get; }
    
    public WeatherForecast(Location location, CurrentConditions currentConditions, IReadOnlyList<DailyForecast> dailyForecasts)
    {
        ArgumentNullException.ThrowIfNull(dailyForecasts);
        if (dailyForecasts.Count != DAY_COUNT)
        {
            throw new ArgumentException($"Weather forecast must contain exactly {DAY_COUNT} daily forecasts.", nameof(dailyForecasts));
        }
        
        // Validate that no element is null
        foreach (var forecast in dailyForecasts)
        {
            if (forecast == null)
            {
                throw new ArgumentException("Daily forecasts cannot contain null elements.", nameof(dailyForecasts));
            }
        }
        
        // Validate that dates are consecutive and ascending
        for (int i = 0; i < dailyForecasts.Count - 1; i++)
        {
            var currentDate = dailyForecasts[i].Date;
            var nextDate = dailyForecasts[i + 1].Date;
            
            if (currentDate.AddDays(1) != nextDate)
            {
                throw new ArgumentException("Daily forecasts must be consecutive calendar days.", nameof(dailyForecasts));
            }
        }
        
        Location = location ?? throw new ArgumentNullException(nameof(location));
        CurrentConditions = currentConditions ?? throw new ArgumentNullException(nameof(currentConditions));
        DailyForecasts = new ReadOnlyCollection<DailyForecast>(dailyForecasts.ToList());
    }
}