using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Locations;

public interface ILocationSearchService
{
    Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default);
}