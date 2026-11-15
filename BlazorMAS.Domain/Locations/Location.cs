namespace BlazorMAS.Domain.Locations;

/// <summary>
/// Selectable place (name, region, country, latitude, longitude, time zone)
/// found by place name or postal code.
/// </summary>
public sealed record Location
{
    private const double MinLatitude = -90d;
    private const double MaxLatitude = 90d;
    private const double MinLongitude = -180d;
    private const double MaxLongitude = 180d;

    /// <summary>The place name.</summary>
    public string Name { get; }

    /// <summary>The region (state, province, ...); may be unknown.</summary>
    public string? Region { get; }

    /// <summary>The country name.</summary>
    public string Country { get; }

    /// <summary>The geographic latitude in degrees (−90..90).</summary>
    public double Latitude { get; }

    /// <summary>The geographic longitude in degrees (−180..180).</summary>
    public double Longitude { get; }

    /// <summary>The IANA time zone identifier; may be unknown.</summary>
    public string? TimeZone { get; }

    /// <summary>
    /// Creates a location, validating all invariants.
    /// </summary>
    /// <param name="name">The place name; must not be <see langword="null"/> or whitespace.</param>
    /// <param name="region">The region; optional, stored trimmed.</param>
    /// <param name="country">The country name; must not be <see langword="null"/> or whitespace.</param>
    /// <param name="latitude">The geographic latitude in degrees (−90..90).</param>
    /// <param name="longitude">The geographic longitude in degrees (−180..180).</param>
    /// <param name="timeZone">The IANA time zone identifier; optional, stored trimmed.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="name"/> or <paramref name="country"/> is <see langword="null"/> or whitespace.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="latitude"/> is outside −90..90 or <paramref name="longitude"/> is outside −180..180.
    /// </exception>
    public Location(string name, string? region, string country, double latitude, double longitude, string? timeZone)
    {
        Name = name is null || string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentException("The location name must not be null or whitespace.", nameof(name))
            : name.Trim();

        Region = region?.Trim();

        Country = country is null || string.IsNullOrWhiteSpace(country)
            ? throw new ArgumentException("The location country must not be null or whitespace.", nameof(country))
            : country.Trim();

        if (latitude is < MinLatitude or > MaxLatitude)
        {
            throw new ArgumentOutOfRangeException(
                nameof(latitude),
                latitude,
                $"Latitude must be between {MinLatitude} and {MaxLatitude}.");
        }

        if (longitude is < MinLongitude or > MaxLongitude)
        {
            throw new ArgumentOutOfRangeException(
                nameof(longitude),
                longitude,
                $"Longitude must be between {MinLongitude} and {MaxLongitude}.");
        }

        Latitude = latitude;
        Longitude = longitude;
        TimeZone = timeZone?.Trim();
    }
}
