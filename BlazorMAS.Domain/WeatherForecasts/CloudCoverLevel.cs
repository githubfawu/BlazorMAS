namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Cloud cover level of a <see cref="CloudCover"/> (UC-02). The icon and the German
/// label are UI concerns (S07).
/// </summary>
public enum CloudCoverLevel
{
    /// <summary>Cloud cover 0–20 %.</summary>
    Clear,

    /// <summary>Cloud cover 21–50 %.</summary>
    Fair,

    /// <summary>Cloud cover 51–80 %.</summary>
    Cloudy,

    /// <summary>Cloud cover 81–100 %.</summary>
    Overcast
}
