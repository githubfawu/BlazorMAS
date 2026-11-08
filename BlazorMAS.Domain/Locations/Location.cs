namespace BlazorMAS.Domain.Locations;

/// <summary>Selectable place found by place name or postal code.</summary>
public sealed record Location
{
    public string Name { get; }
    public string? Region { get; }
    public string Country { get; }
    public double Latitude { get; }
    public double Longitude { get; }
    public string? TimeZone { get; }

    public Location(string name, string? region, string country, double latitude, double longitude, string? timeZone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(country);
        ArgumentOutOfRangeException.ThrowIfLessThan(latitude, -90d);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(latitude, 90d);
        ArgumentOutOfRangeException.ThrowIfLessThan(longitude, -180d);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(longitude, 180d);

        Name = name.Trim();
        Region = region?.Trim();
        Country = country.Trim();
        Latitude = latitude;
        Longitude = longitude;
        TimeZone = timeZone?.Trim();
    }
}
