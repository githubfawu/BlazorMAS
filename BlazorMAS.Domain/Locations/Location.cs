namespace BlazorMAS.Domain.Locations;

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
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("Country cannot be null or whitespace.", nameof(country));
        }

        if (latitude is not (>= -90 and <= 90))
        {
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");
        }

        if (longitude is not (>= -180 and <= 180))
        {
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");
        }

        Name = name.Trim();
        Region = region?.Trim();
        Country = country.Trim();
        Latitude = latitude;
        Longitude = longitude;
        TimeZone = timeZone?.Trim();
    }
}