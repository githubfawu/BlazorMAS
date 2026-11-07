namespace BlazorMAS.Domain.Locations;

/// <summary>
/// User-entered search text (place name or postal code, any country), validated and normalized.
/// </summary>
public sealed record LocationQuery
{
    /// <summary>Minimum number of characters a search text must have.</summary>
    public const int MIN_LENGTH = 2;

    /// <summary>Maximum number of characters kept from a search text.</summary>
    public const int MAX_LENGTH = 100;

    /// <summary>The normalized (trimmed, length-limited) search text.</summary>
    public string Value { get; }

    private LocationQuery(string value) => Value = value;

    /// <summary>
    /// Creates a validated <see cref="LocationQuery"/> from raw user input.
    /// Returns <see langword="null"/> when the input is null, whitespace, or shorter than
    /// <see cref="MIN_LENGTH"/> (EC-01a); longer inputs are truncated to <see cref="MAX_LENGTH"/>.
    /// </summary>
    public static LocationQuery? Create(string? input)
    {
        // SECURITY: review required — user free text leaves the system; enforce length limit.
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        var trimmed = input.Trim();

        // EC-01a: too short to search — no query, no provider call.
        if (trimmed.Length < MIN_LENGTH)
        {
            return null;
        }

        // Decision 1: keep the first MAX_LENGTH characters, never throw.
        return trimmed.Length > MAX_LENGTH
            ? new LocationQuery(trimmed[..MAX_LENGTH])
            : new LocationQuery(trimmed);
    }
}
