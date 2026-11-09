using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Weather data of one <see cref="Location"/> (UC-02): current conditions plus
/// <see cref="DAY_COUNT"/> daily forecasts (today + next 4 days).
/// </summary>
public sealed class WeatherForecast
{
    /// <summary>The number of daily forecasts (today + next 4 days).</summary>
    public const int DAY_COUNT = 5;

    /// <summary>The location of this forecast.</summary>
    public Location Location { get; }

    /// <summary>The current conditions of the location.</summary>
    public CurrentConditions CurrentConditions { get; }

    /// <summary>The daily forecasts (today + next 4 days), in ascending date order.</summary>
    public IReadOnlyList<DailyForecast> DailyForecasts { get; }

    /// <summary>
    /// Creates a <see cref="WeatherForecast"/>.
    /// </summary>
    /// <param name="location">The location of the forecast.</param>
    /// <param name="currentConditions">The current conditions of the location.</param>
    /// <param name="dailyForecasts">
    /// Exactly <see cref="DAY_COUNT"/> daily forecasts with consecutive ascending dates
    /// (decision 2).
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="location"/>, <paramref name="currentConditions"/> or
    /// <paramref name="dailyForecasts"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="dailyForecasts"/> does not contain exactly <see cref="DAY_COUNT"/>
    /// forecasts, or their dates are not consecutive ascending calendar days (decision 2).
    /// </exception>
    public WeatherForecast(Location location, CurrentConditions currentConditions, IReadOnlyList<DailyForecast> dailyForecasts)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(currentConditions);
        ArgumentNullException.ThrowIfNull(dailyForecasts);

        if (dailyForecasts.Count != DAY_COUNT)
        {
            throw new ArgumentException($"Expected exactly {DAY_COUNT} daily forecasts.", nameof(dailyForecasts));
        }

        for (var i = 1; i < dailyForecasts.Count; i++)
        {
            if (dailyForecasts[i].Date != dailyForecasts[i - 1].Date.AddDays(1))
            {
                throw new ArgumentException("Daily forecast dates must be consecutive ascending calendar days.", nameof(dailyForecasts));
            }
        }

        Location = location;
        CurrentConditions = currentConditions;
        DailyForecasts = dailyForecasts.ToArray();
    }
}
