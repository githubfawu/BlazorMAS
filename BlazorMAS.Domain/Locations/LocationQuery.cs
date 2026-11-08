namespace BlazorMAS.Domain.Locations;

/// <summary>User-entered search text (place name or postal code, any country).</summary>
public sealed record LocationQuery
{
    public const int MIN_LENGTH = 2;
    public const int MAX_LENGTH = 100;

    public string Value { get; }

    private LocationQuery(string value) => Value = value;

    /// <summary>Creates a query from user input; returns <c>null</c> when the trimmed input is shorter than <see cref="MIN_LENGTH"/>.</summary>
    public static LocationQuery? Create(string? input)
    {
        var trimmed = input?.Trim();

        return trimmed switch
        {
            null => null,
            { Length: < MIN_LENGTH } => null,
            { Length: > MAX_LENGTH } => new LocationQuery(trimmed[..MAX_LENGTH]),
            _ => new LocationQuery(trimmed)
        };
    }
}
