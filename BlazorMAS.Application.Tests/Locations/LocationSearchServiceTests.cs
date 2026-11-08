using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Application.Tests.Locations;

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

    // UC-01: SearchLocation with place name
    [TestMethod]
    public async Task LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations()
    {
        // Arrange
        var searchText = "Berlin";
        var expectedLocations = new List<Location>
        {
            new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin"),
            new Location("Berlin", "Brandenburg", "Germany", 52.4, 13.0, "Europe/Berlin")
        };
        
        _fakeProvider.SetExpectedLocations(expectedLocations);

        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.AreEqual(2, result.Count);
        Assert.IsTrue(_fakeProvider.WasCalled);
        Assert.AreEqual(1, _fakeProvider.CallCount);
    }

    // UC-01: SearchLocation with postal code
    [TestMethod]
    public async Task LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations()
    {
        // Arrange
        var searchText = "10115";
        var expectedLocations = new List<Location>
        {
            new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin")
        };
        
        _fakeProvider.SetExpectedLocations(expectedLocations);

        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.AreEqual(1, result.Count);
        Assert.IsTrue(_fakeProvider.WasCalled);
        Assert.AreEqual(1, _fakeProvider.CallCount);
    }

    // EC-01a: SearchLocation when query too short
    [TestMethod]
    public async Task LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall()
    {
        // Arrange
        var searchText = "a"; // Too short

        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.AreEqual(0, result.Count);
        Assert.IsFalse(_fakeProvider.WasCalled);
        Assert.AreEqual(0, _fakeProvider.CallCount);
    }

    // EC-01b: SearchLocation when no match
    [TestMethod]
    public async Task LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult()
    {
        // Arrange
        var searchText = "NonExistentPlace";
        _fakeProvider.SetExpectedLocations(new List<Location>());

        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.AreEqual(0, result.Count);
        Assert.IsTrue(_fakeProvider.WasCalled);
        Assert.AreEqual(1, _fakeProvider.CallCount);
    }
}

/// <summary>
/// A fake implementation of ILocationProvider that counts calls
/// </summary>
public sealed class FakeLocationProvider : ILocationProvider
{
    private IReadOnlyList<Location> _expectedLocations = [];
    private bool _wasCalled = false;
    private int _callCount = 0;

    public bool WasCalled => _wasCalled;
    public int CallCount => _callCount;

    public void SetExpectedLocations(IReadOnlyList<Location> locations)
    {
        _expectedLocations = locations;
    }

    public async Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        _wasCalled = true;
        _callCount++;
        return await Task.FromResult(_expectedLocations);
    }
}