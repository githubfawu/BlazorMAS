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
        
        var trimmedInput = input.Trim();
        
        if (trimmedInput.Length < MIN_LENGTH)
        {
            return null;
        }
        
        if (trimmedInput.Length > MAX_LENGTH)
        {
            trimmedInput = trimmedInput[..MAX_LENGTH];
        }
        
        return new LocationQuery(trimmedInput);
    }
}