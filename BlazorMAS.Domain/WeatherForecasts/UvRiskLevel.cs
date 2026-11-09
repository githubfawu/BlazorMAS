namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// WHO category of a <see cref="UvIndex"/> (UC-04).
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
    Extreme
}
