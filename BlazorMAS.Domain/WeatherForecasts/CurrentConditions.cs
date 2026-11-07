namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Current conditions of a <see cref="Locations.Location"/> at forecast load time (UC-02):
/// the current temperature in °C.
/// </summary>
/// <param name="Temperature">The current temperature.</param>
public sealed record CurrentConditions(Temperature Temperature);
