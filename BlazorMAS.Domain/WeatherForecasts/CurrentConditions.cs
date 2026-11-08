namespace BlazorMAS.Domain.WeatherForecasts;

public sealed record CurrentConditions(Temperature Temperature, WindSpeed WindSpeed, GustSpeed GustSpeed);