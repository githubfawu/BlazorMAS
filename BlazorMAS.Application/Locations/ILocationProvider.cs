using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

public interface ILocationProvider
{
    Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken);
}