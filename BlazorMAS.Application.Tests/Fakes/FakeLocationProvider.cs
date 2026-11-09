using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;

namespace BlazorMAS.Application.Tests.Fakes;

public sealed class FakeLocationProvider : ILocationProvider
{
    public int CallCount { get; private set; }
    public bool ShouldReturnEmpty { get; set; }
    
    public FakeLocationProvider(bool shouldReturnEmpty = false)
    {
        ShouldReturnEmpty = shouldReturnEmpty;
    }
    
    public Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        CallCount++;
        
        if (ShouldReturnEmpty)
        {
            return Task.FromResult<IReadOnlyList<Location>>(Array.Empty<Location>());
        }
        
        // Return a fake location for testing
        var fakeLocation = new Location(
            name: "Test Location",
            region: "Test Region",
            country: "Test Country",
            latitude: 52.5200,
            longitude: 13.4050,
            timeZone: "Europe/Berlin"
        );
        
        return Task.FromResult<IReadOnlyList<Location>>(new[] { fakeLocation });
    }
}