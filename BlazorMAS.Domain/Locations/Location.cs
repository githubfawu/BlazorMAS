namespace BlazorMAS.Domain.Locations;

/// <summary>
/// A selectable place (name, region, country, coordinates, time zone) found by place name or postal code.
/// </summary>
public sealed record Location
{
    /// <summary>Display name of the place.</summary>
    public string Name { get; }

    /// <summary>Optional region/administrative area of the place.</summary>
    public string? Region { get; }

    /// <summary>Country of the place.</summary>
    public string Country { get; }

    /// <summary>Latitude in degrees, −90..90.</summary>
    public double Latitude { get; }

    /// <summary>Longitude in degrees, −180..180.</summary>
    public double Longitude { get; }

    /// <summary>Optional IANA time zone identifier of the place.</summary>
    public string? TimeZone { get; }

    /// <summary>
    /// Creates a validated <see cref="Location"/>.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> or <paramref name="country"/> is null or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the coordinates are out of range.</exception>
    public Location(string name, string? region, string country, double latitude, double longitude, string? timeZone)
    {
        // Decision 2: required parts must be present.
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A location needs a name.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("A location needs a country.", nameof(country));
        }

        if (latitude is < -90 or > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(latitude), latitude, "Latitude must be between -90 and 90 degrees.");
        }

        if (longitude is < -180 or > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(longitude), longitude, "Longitude must be between -180 and 180 degrees.");
        }

        Name = name.Trim();
        Region = string.IsNullOrWhiteSpace(region) ? null : region.Trim();
        Country = country.Trim();
        Latitude = latitude;
        Longitude = longitude;
        TimeZone = string.IsNullOrWhiteSpace(timeZone) ? null : timeZone.Trim();
    }
}
