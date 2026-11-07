namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Temperature in degrees Celsius (UC-02). Decision 4: no range check — a complete
/// record is accepted as-is.
/// </summary>
public sealed record Temperature(double Celsius);
