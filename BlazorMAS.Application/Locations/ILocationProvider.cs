using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

/// <summary>
/// Abstraction over the geocoding provider that resolves user search text into <see cref="Location"/>s.
/// Implemented in the Infrastructure layer (S02).
/// </summary>
public interface ILocationProvider
{
    /// <summary>
    /// Finds locations matching the given query.
    /// </summary>
    /// <param name="query">The validated user search text.</param>
    /// <param name="cancellationToken">Token to cancel the provider call.</param>
    /// <returns>The matching locations, or an empty list when the provider finds no match (EC-01b).</returns>
    Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken);
}
