namespace BlazorMAS.Domain.WeatherForecasts;

/// <summary>
/// Cloud cover category derived from a percentage (UC-02): Clear (0–20 %), Fair (21–50 %),
/// Cloudy (51–80 %), Overcast (81–100 %). Icon and German label are UI concerns (S07).
/// </summary>
public enum CloudCoverLevel
{
    /// <summary>0–20 % cloud cover.</summary>
    Clear,

    /// <summary>21–50 % cloud cover.</summary>
    Fair,

    /// <summary>51–80 % cloud cover.</summary>
    Cloudy,

    /// <summary>81–100 % cloud cover.</summary>
    Overcast,
}
