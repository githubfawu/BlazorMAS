using BlazorMAS.Domain.Locations;
using BlazorMAS.Application.Locations;

namespace BlazorMAS.Tests.Fakes;

public class FakeLocationSearchService : ILocationSearchService
{
    public Task<IReadOnlyList<Location>> SearchLocationAsync(string? searchText, CancellationToken cancellationToken = default)
    {
        // Return a simple mock result
        var locations = new List<Location>
        {
            new Location("New York", "NY", "US", 40.7128, -74.0060, "America/New_York"),
            new Location("Los Angeles", "CA", "US", 34.0522, -118.2437, "America/Los_Angeles"),
            new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin")
        };
        
        return Task.FromResult<IReadOnlyList<Location>>(locations);
    }
}