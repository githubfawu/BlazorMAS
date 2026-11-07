namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// WHO category of a <see cref="UvIndex"/>: Low (0–2), Moderate (3–5), High (6–7),
/// VeryHigh (8–10), Extreme (11+). Boundaries belong to the higher level (EC-04a).
/// </summary>
public enum UvRiskLevel
{
    /// <summary>UV index 0–2.</summary>
    Low,

    /// <summary>UV index 3–5.</summary>
    Moderate,

    /// <summary>UV index 6–7.</summary>
    High,

    /// <summary>UV index 8–10.</summary>
    VeryHigh,

    /// <summary>UV index 11 and above.</summary>
    Extreme,
}
