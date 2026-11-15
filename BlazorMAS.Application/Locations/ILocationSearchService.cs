using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// Application service that searches for locations by place name or postal code (UC-01).
/// </summary>
public interface ILocationSearchService
{
    /// <summary>
    /// Searches for locations from raw user input.
    /// </summary>
    /// <param name="searchText">Raw search text entered by the user; may be <see langword="null"/>.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A list of matching locations. Returns an empty list when the input is too short
    /// (EC-01a) or when the provider finds no match (EC-01b).
    /// </returns>
    Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default);
}
