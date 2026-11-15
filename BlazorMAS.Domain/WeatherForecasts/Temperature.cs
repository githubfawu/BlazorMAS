namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Temperature in degrees Celsius (UC-02). No range check is applied.
/// </summary>
/// <param name="celsius">The temperature in degrees Celsius.</param>
public sealed record Temperature(double Celsius);
