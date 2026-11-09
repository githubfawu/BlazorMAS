namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Temperature in degrees Celsius (UC-02). A complete record without range checks
/// (decision 4).
/// </summary>
/// <param name="Celsius">The temperature in degrees Celsius.</param>
public sealed record Temperature(double Celsius);
