namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Current temperature in °C of the selected location (UC-02).
/// </summary>
/// <param name="Temperature">The current temperature.</param>
public sealed record CurrentConditions(Temperature Temperature);
