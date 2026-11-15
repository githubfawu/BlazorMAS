namespace BlazorMAS.Domain.Locations;

/// <summary>
/// User-entered search text (place name or postal code, any country).
/// </summary>
public sealed record LocationQuery
{
    /// <summary>Minimum number of characters required to trigger a provider call (EC-01a).</summary>
    public const int MIN_LENGTH = 2;

    /// <summary>Maximum number of characters accepted; longer input is truncated to this length.</summary>
    public const int MAX_LENGTH = 100;

    /// <summary>The trimmed search text.</summary>
    public string Value { get; }

    private LocationQuery(string value) => Value = value;

    /// <summary>
    /// Creates a query from raw user input.
    /// </summary>
    /// <param name="input">Raw search text; may be <see langword="null"/> or contain surrounding whitespace.</param>
    /// <returns>
    /// A trimmed query, or <see langword="null"/> when the input is <see langword="null"/>,
    /// whitespace, or shorter than <see cref="MIN_LENGTH"/> characters (EC-01a).
    /// Input longer than <see cref="MAX_LENGTH"/> characters is truncated to the first
    /// <see cref="MAX_LENGTH"/> characters.
    /// </returns>
    public static LocationQuery? Create(string? input)
    {
        var value = input?.Trim();

        if (value is null || value.Length < MIN_LENGTH)
        {
            return null;
        }

        return new LocationQuery(value.Length > MAX_LENGTH ? value[..MAX_LENGTH] : value);
    }
}
