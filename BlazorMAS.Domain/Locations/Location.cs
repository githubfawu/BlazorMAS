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
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name cannot be null or whitespace.", nameof(name)) : name.Trim();
        Region = region?.Trim();
        Country = string.IsNullOrWhiteSpace(country) ? throw new ArgumentException("Country cannot be null or whitespace.", nameof(country)) : country.Trim();
        
        if (latitude < -90 || latitude > 90)
        {
            throw new ArgumentOutOfRangeException(nameof(latitude), "Latitude must be between -90 and 90.");
        }
        
        if (longitude < -180 || longitude > 180)
        {
            throw new ArgumentOutOfRangeException(nameof(longitude), "Longitude must be between -180 and 180.");
        }
        
        Latitude = latitude;
        Longitude = longitude;
        TimeZone = timeZone?.Trim();
    }
}