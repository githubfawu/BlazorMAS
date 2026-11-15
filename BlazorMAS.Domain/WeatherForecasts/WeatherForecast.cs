using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Weather data of one <see cref="Location"/>: current conditions plus
/// <see cref="DAY_COUNT"/> daily forecasts (today + next 4 days) (UC-02).
/// </summary>
public sealed class WeatherForecast
{
    /// <summary>The number of daily forecasts in a weather forecast (today + next 4 days).</summary>
    public const int DAY_COUNT = 5;

    /// <summary>The location this forecast applies to.</summary>
    public Location Location { get; }

    /// <summary>The current conditions at the location.</summary>
    public CurrentConditions CurrentConditions { get; }

    /// <summary>The daily forecasts (today + next 4 days), in ascending date order.</summary>
    public IReadOnlyList<DailyForecast> DailyForecasts { get; }

    /// <summary>
    /// Creates a weather forecast, validating all invariants.
    /// </summary>
    /// <param name="location">The location; must not be <see langword="null"/>.</param>
    /// <param name="currentConditions">The current conditions; must not be <see langword="null"/>.</param>
    /// <param name="dailyForecasts">
    /// The daily forecasts; must contain exactly <see cref="DAY_COUNT"/> entries
    /// with consecutive ascending dates. Must not be <see langword="null"/>.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="location"/>, <paramref name="currentConditions"/>, or
    /// <paramref name="dailyForecasts"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// <paramref name="dailyForecasts"/> does not contain exactly <see cref="DAY_COUNT"/>
    /// entries, or the dates are not consecutive and ascending.
    /// </exception>
    public WeatherForecast(Location location, CurrentConditions currentConditions, IReadOnlyList<DailyForecast> dailyForecasts)
    {
        Location = location is null
            ? throw new ArgumentNullException(nameof(location))
            : location;
        CurrentConditions = currentConditions is null
            ? throw new ArgumentNullException(nameof(currentConditions))
            : currentConditions;

        if (dailyForecasts is null)
        {
            throw new ArgumentNullException(nameof(dailyForecasts));
        }

        if (dailyForecasts.Count != DAY_COUNT)
        {
            throw new ArgumentException(
                $"A weather forecast must contain exactly {DAY_COUNT} daily forecasts.",
                nameof(dailyForecasts));
        }

        for (var i = 1; i < dailyForecasts.Count; i++)
        {
            if (dailyForecasts[i].Date != dailyForecasts[i - 1].Date.AddDays(1))
            {
                throw new ArgumentException(
                    "Daily forecasts must have consecutive ascending dates.",
                    nameof(dailyForecasts));
            }
        }

        DailyForecasts = dailyForecasts.ToList().AsReadOnly();
    }
}
