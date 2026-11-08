namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record WindSpeed
{
    public double KilometersPerHour { get; }
    
    public WindSpeed(double kilometersPerHour)
    {
        if (kilometersPerHour < 0 || double.IsNaN(kilometersPerHour) || double.IsInfinity(kilometersPerHour))
        {
            throw new ArgumentOutOfRangeException(nameof(kilometersPerHour), "Wind speed cannot be negative, NaN, or infinity.");
        }
        
        KilometersPerHour = kilometersPerHour;
    }
}