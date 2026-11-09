namespace BlazorMAS.Application.Locations;

public interface ILocationSearchService
{
    Task<IReadOnlyList<BlazorMAS.Domain.Locations.Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default);
}