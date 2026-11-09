using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// Use case UC-01: search locations by place name or postal code.
/// </summary>
public interface ILocationSearchService
{
    /// <summary>
    /// Searches locations for the given raw search text (UC-01).
    /// Text shorter than <see cref="LocationQuery.MIN_LENGTH"/> characters yields an empty
    /// result without a provider call (EC-01a); a provider without matches yields an empty
    /// result (EC-01b).
    /// </summary>
    /// <param name="searchText">Raw user-entered search text (may be null or whitespace).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The matching locations; empty when the query is too short or nothing matches.</returns>
    Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default);
}
