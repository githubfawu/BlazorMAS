using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging.Abstractions;

namespace MAS_BlazorWebApp.Application.Tests.Locations;

[TestClass]
public sealed class LocationSearchServiceTests
{
    private FakeLocationProvider _fakeProvider = null!;
    private LocationSearchService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _fakeProvider = new FakeLocationProvider();
        _service = new LocationSearchService(_fakeProvider, NullLogger<LocationSearchService>.Instance);
    }

    // UC-01: Happy path with place name
    [TestMethod]
    public async Task LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations()
    {
        // Arrange
        var searchText = "Berlin";
        
        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _fakeProvider.CallCount);
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("Berlin", result[0].Name);
        Assert.AreEqual("Germany", result[0].Country);
    }

    // UC-01: Happy path with postal code
    [TestMethod]
    public async Task LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations()
    {
        // Arrange
        var searchText = "10115";
        
        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _fakeProvider.CallCount);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Berlin", result[0].Name);
    }

    // EC-01a: Query too short
    [TestMethod]
    public async Task LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall()
    {
        // Arrange
        var searchText = "a"; // Too short
        
        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.AreEqual(0, _fakeProvider.CallCount);
        Assert.AreEqual(0, result.Count);
    }

    // EC-01b: No match found
    [TestMethod]
    public async Task LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult()
    {
        // Arrange
        var searchText = "NonExistentPlace";
        
        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _fakeProvider.CallCount);
        Assert.AreEqual(0, result.Count);
    }
}

// Fake implementation for testing
public class FakeLocationProvider : ILocationProvider
{
    public int CallCount { get; private set; } = 0;

    public async Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        CallCount++;
        
        // Simulate different responses based on query
        if (query.Value == "Berlin")
        {
            return [
                new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin"),
                new Location("Berlin Heights", "Ohio", "United States", 41.45, -81.55, "America/New_York")
            ];
        }
        else if (query.Value == "10115")
        {
            return [new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin")];
        }
        else if (query.Value == "NonExistentPlace")
        {
            return []; // Empty result
        }
        
        // Default case - return empty list
        return [];
    }
}