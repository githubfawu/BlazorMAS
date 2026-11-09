namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record WindSpeed
{
    public double KilometersPerHour { get; }
    
    public WindSpeed(double kilometersPerHour)
    {
        // TODO: decision 3
        // Validate that wind speed is non-negative and not NaN
        if (kilometersPerHour < 0 || double.IsNaN(kilometersPerHour))
        {
            throw new ArgumentOutOfRangeException(nameof(kilometersPerHour), "Wind speed must be a non-negative, finite number.");
        }
        
        KilometersPerHour = kilometersPerHour;
    }
}