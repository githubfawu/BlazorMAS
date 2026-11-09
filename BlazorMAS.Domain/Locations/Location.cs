namespace BlazorMAS.Domain.Locations;

/// <summary>
/// Selectable place (name, region, country, latitude, longitude, time zone)
/// found by place name or postal code.
/// </summary>
public sealed record Location
{
    /// <summary>Place name (required).</summary>
    public string Name { get; }

    /// <summary>Region (optional, stored trimmed).</summary>
    public string? Region { get; }

    /// <summary>Country (required).</summary>
    public string Country { get; }

    /// <summary>Latitude in degrees, between -90 and 90.</summary>
    public double Latitude { get; }

    /// <summary>Longitude in degrees, between -180 and 180.</summary>
    public double Longitude { get; }

    /// <summary>Time zone (optional, stored trimmed).</summary>
    public string? TimeZone { get; }

    /// <summary>
    /// Creates a <see cref="Location"/>.
    /// <paramref name="name"/>/<paramref name="country"/> must not be null or whitespace
    /// (<see cref="ArgumentException"/>); <paramref name="latitude"/> outside -90..90 or
    /// <paramref name="longitude"/> outside -180..180 throws <see cref="ArgumentOutOfRangeException"/>;
    /// <paramref name="region"/>/<paramref name="timeZone"/> are optional and stored trimmed (decision 2).
    /// </summary>
    public Location(string name, string? region, string country, double latitude, double longitude, string? timeZone)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name must not be null or whitespace.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("Country must not be null or whitespace.", nameof(country));
        }

        if (latitude is < -90 or > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");
        }

        if (longitude is < -180 or > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");
        }

        Name = name;
        Region = region?.Trim();
        Country = country;
        Latitude = latitude;
        Longitude = longitude;
        TimeZone = timeZone?.Trim();
    }
}
