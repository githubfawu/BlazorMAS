namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Cloudiness category of a <see cref="CloudCover"/>: Clear (0–20 %), Fair (21–50 %),
/// Cloudy (51–80 %), Overcast (81–100 %).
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
