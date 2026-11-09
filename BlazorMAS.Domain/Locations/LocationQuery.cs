namespace BlazorMAS.Domain.Locations;

/// <summary>
/// User-entered search text (place name or postal code, any country).
/// </summary>
public sealed record LocationQuery
{
    /// <summary>Minimum number of characters for a valid query (EC-01a).</summary>
    public const int MIN_LENGTH = 2;

    /// <summary>Maximum number of characters kept from a query (decision 1).</summary>
    public const int MAX_LENGTH = 100;

    /// <summary>The trimmed (and possibly truncated) search text.</summary>
    public string Value { get; }

    private LocationQuery(string value) => Value = value;

    /// <summary>
    /// Creates a <see cref="LocationQuery"/> from raw user input.
    /// Trims the input; returns <c>null</c> when the result is null, whitespace or shorter than
    /// <see cref="MIN_LENGTH"/> (EC-01a); keeps only the first <see cref="MAX_LENGTH"/> characters
    /// of longer input (decision 1).
    /// </summary>
    public static LocationQuery? Create(string? input)
    {
        var trimmed = input?.Trim();
        return trimmed is { Length: >= MIN_LENGTH }
            ? new LocationQuery(trimmed.Length > MAX_LENGTH ? trimmed[..MAX_LENGTH] : trimmed)
            : null;
    }
}
