namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Wind speed in kilometers per hour, used for the daily wind peak and gust peak (UC-02).
/// </summary>
public sealed record WindSpeed
{
    /// <summary>The wind speed in km/h (non-negative, not <see cref="double.NaN"/>).</summary>
    public double KilometersPerHour { get; }

    /// <summary>
    /// Creates a wind speed from a provider value.
    /// </summary>
    /// <param name="kilometersPerHour">
    /// The wind speed in km/h; must be non-negative and not <see cref="double.NaN"/>.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="kilometersPerHour"/> is negative or <see cref="double.NaN"/>.
    /// </exception>
    public WindSpeed(double kilometersPerHour)
    {
        if (kilometersPerHour is < 0 or double.NaN)
        {
            throw new ArgumentOutOfRangeException(nameof(kilometersPerHour), kilometersPerHour, "Wind speed must be a non-negative number.");
        }

        KilometersPerHour = kilometersPerHour;
    }
}
