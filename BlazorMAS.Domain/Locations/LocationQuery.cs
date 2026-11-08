namespace BlazorMAS.Domain.Locations;

public sealed record LocationQuery
{
    public const int MIN_LENGTH = 2;
    public const int MAX_LENGTH = 100;
    public string Value { get; }

    private LocationQuery(string value) => Value = value;

    public static LocationQuery? Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        var trimmed = input.Trim();
        
        if (trimmed.Length < MIN_LENGTH)
        {
            return null;
        }
        
        if (trimmed.Length > MAX_LENGTH)
        {
            trimmed = trimmed[..MAX_LENGTH];
        }
        
        return new LocationQuery(trimmed);
    }
}