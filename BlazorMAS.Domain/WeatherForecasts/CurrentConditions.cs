namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>Current conditions of a location.</summary>
public sealed record CurrentConditions
{
    public Temperature Temperature { get; }

    /// <exception cref="ArgumentNullException"><paramref name="temperature"/> is <c>null</c>.</exception>
    public CurrentConditions(Temperature temperature)
    {
        ArgumentNullException.ThrowIfNull(temperature);

        Temperature = temperature;
    }
}
