using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// Abstraction for a geocoding provider that resolves a <see cref="LocationQuery"/> to matching <see cref="Location"/>s.
/// </summary>
public interface ILocationProvider
{
    /// <summary>
    /// Finds locations matching the given query.
    /// </summary>
    /// <param name="query">The validated search query.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A list of matching locations; empty when no match is found (EC-01b).</returns>
    Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken);
}
