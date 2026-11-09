namespace BlazorMAS.Application.Locations;

public interface ILocationProvider
{
    Task<IReadOnlyList<BlazorMAS.Domain.Locations.Location>> FindLocationsAsync(BlazorMAS.Domain.Locations.LocationQuery query, CancellationToken cancellationToken);
}