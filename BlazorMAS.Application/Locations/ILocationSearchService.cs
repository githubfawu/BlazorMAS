using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// Application service for UC-01 SearchLocation.
/// </summary>
public interface ILocationSearchService
{
    /// <summary>
    /// Searches locations for the given raw search text.
    /// </summary>
    /// <param name="searchText">Raw user input (place name or postal code, any country).</param>
    /// <param name="cancellationToken">Token to cancel the search.</param>
    /// <returns>
    /// An empty list when the text is too short (EC-01a) or the provider finds no match (EC-01b);
    /// otherwise the matching locations (UC-01).
    /// </returns>
    Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default);
}
