namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Wind speed in km/h (UC-02); used for the daily wind peak and gust peak.
/// </summary>
public sealed record WindSpeed
{
    /// <summary>The wind speed in km/h (non-negative and not <see cref="double.NaN"/>).</summary>
    public double KilometersPerHour { get; }

    /// <summary>
    /// Creates a <see cref="WindSpeed"/> from a provider value.
    /// </summary>
    /// <param name="kilometersPerHour">The wind speed in km/h.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="kilometersPerHour"/> is negative or <see cref="double.NaN"/> (decision 3).
    /// </exception>
    public WindSpeed(double kilometersPerHour)
    {
        if (kilometersPerHour < 0 || double.IsNaN(kilometersPerHour))
        {
            throw new ArgumentOutOfRangeException(nameof(kilometersPerHour), kilometersPerHour, "Wind speed must be a non-negative number and not NaN.");
        }

        KilometersPerHour = kilometersPerHour;
    }
}
