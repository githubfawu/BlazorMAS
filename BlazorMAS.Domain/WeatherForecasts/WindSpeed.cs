namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Wind speed in km/h (UC-02); used for the daily wind peak and gust peak.
/// </summary>
public sealed record WindSpeed
{
    /// <summary>The wind speed in kilometres per hour.</summary>
    public double KilometersPerHour { get; }

    /// <summary>
    /// Creates a validated <see cref="WindSpeed"/>.
    /// Decision 3: a negative or <see cref="double.NaN"/> value throws
    /// <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    /// <param name="kilometersPerHour">The non-negative, non-NaN wind speed in km/h.</param>
    /// <exception cref="ArgumentOutOfRangeException">The value is negative or NaN.</exception>
    public WindSpeed(double kilometersPerHour)
    {
        if (double.IsNaN(kilometersPerHour) || kilometersPerHour < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kilometersPerHour), kilometersPerHour, "The wind speed must be a non-negative number.");
        }

        KilometersPerHour = kilometersPerHour;
    }
}
