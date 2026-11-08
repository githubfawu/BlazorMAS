namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>Wind speed in km/h (non-negative, not NaN).</summary>
public sealed record WindSpeed
{
    public double KilometersPerHour { get; }

    /// <exception cref="ArgumentOutOfRangeException">The value is negative or NaN.</exception>
    public WindSpeed(double kilometersPerHour)
    {
        if (double.IsNaN(kilometersPerHour) || kilometersPerHour < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kilometersPerHour), kilometersPerHour, "Wind speed must be a non-negative number.");
        }

        KilometersPerHour = kilometersPerHour;
    }
}
