using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>Weather data of one location: current conditions plus today and the next four days.</summary>
public sealed class WeatherForecast
{
    public const int DAY_COUNT = 5;

    public Location Location { get; }
    public CurrentConditions CurrentConditions { get; }
    public IReadOnlyList<DailyForecast> DailyForecasts { get; }

    /// <exception cref="ArgumentNullException">An argument is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">The list is not exactly <see cref="DAY_COUNT"/> consecutive ascending days.</exception>
    public WeatherForecast(Location location, CurrentConditions currentConditions, IReadOnlyList<DailyForecast> dailyForecasts)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(currentConditions);
        ArgumentNullException.ThrowIfNull(dailyForecasts);

        if (dailyForecasts.Count != DAY_COUNT || dailyForecasts.Any(day => day is null))
        {
            throw new ArgumentException($"Exactly {DAY_COUNT} daily forecasts are required.", nameof(dailyForecasts));
        }

        for (var i = 1; i < dailyForecasts.Count; i++)
        {
            if (dailyForecasts[i].Date != dailyForecasts[i - 1].Date.AddDays(1))
            {
                throw new ArgumentException("Daily forecasts must be consecutive ascending days.", nameof(dailyForecasts));
            }
        }

        Location = location;
        CurrentConditions = currentConditions;
        DailyForecasts = dailyForecasts.ToList().AsReadOnly();
    }
}
