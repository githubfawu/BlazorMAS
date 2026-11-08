using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

/// <summary>UC-01 SearchLocation.</summary>
public interface ILocationSearchService
{
    /// <summary>Searches Locations by place name or postal code.</summary>
    /// <param name="searchText">The user-entered text.</param>
    /// <param name="cancellationToken">Cancels the search.</param>
    /// <returns>The matching Locations; empty when the text is too short or nothing matches.</returns>
    Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default);
}
