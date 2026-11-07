using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Aggregate root: weather data of one <see cref="Location"/> — current conditions plus
/// <see cref="DAY_COUNT"/> daily forecasts (today + next 4 days) for UC-02.
/// </summary>
public sealed class WeatherForecast
{
    /// <summary>Number of daily forecasts a forecast contains (today + next 4 days, UC-02).</summary>
    public const int DAY_COUNT = 5;

    /// <summary>The location the forecast belongs to.</summary>
    public Location Location { get; }

    /// <summary>Current conditions at load time (shown for today only, UC-02).</summary>
    public CurrentConditions CurrentConditions { get; }

    /// <summary>
    /// The <see cref="DAY_COUNT"/> daily forecasts in ascending, consecutive calendar order.
    /// </summary>
    public IReadOnlyList<DailyForecast> DailyForecasts { get; }

    /// <summary>
    /// Creates a validated <see cref="WeatherForecast"/> and stores a read-only copy of the
    /// given list (decision 2). The number of forecasts must be exactly <see cref="DAY_COUNT"/>
    /// and the dates must be consecutive and ascending; otherwise an
    /// <see cref="ArgumentException"/> is thrown. Null arguments throw
    /// <see cref="ArgumentNullException"/>.
    /// </summary>
    /// <param name="location">The location the forecast belongs to.</param>
    /// <param name="currentConditions">The current conditions at load time.</param>
    /// <param name="dailyForecasts">Today plus the next 4 days in ascending order.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentException">The list does not contain exactly <see cref="DAY_COUNT"/> forecasts with consecutive ascending dates.</exception>
    public WeatherForecast(Location location, CurrentConditions currentConditions, IReadOnlyList<DailyForecast> dailyForecasts)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(currentConditions);
        ArgumentNullException.ThrowIfNull(dailyForecasts);

        // Decision 2 / UC-02: exactly today plus the next four days, in calendar order.
        if (dailyForecasts.Count != DAY_COUNT)
        {
            throw new ArgumentException(
                $"A weather forecast needs exactly {DAY_COUNT} daily forecasts.",
                nameof(dailyForecasts));
        }

        for (var i = 1; i < dailyForecasts.Count; i++)
        {
            if (dailyForecasts[i].Date != dailyForecasts[i - 1].Date.AddDays(1))
            {
                throw new ArgumentException(
                    "The daily forecasts must have consecutive ascending dates.",
                    nameof(dailyForecasts));
            }
        }

        Location = location;
        CurrentConditions = currentConditions;
        DailyForecasts = [.. dailyForecasts];
    }
}
