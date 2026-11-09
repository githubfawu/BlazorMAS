using BlazorMAS.Application.Locations;
using BlazorMAS.Application.Tests.Fakes;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Application.Tests.Locations;

[TestClass]
[DoNotParallelize]
public sealed class LocationSearchServiceTests
{
    private FakeLocationProvider _fakeLocationProvider = null!;
    private LocationSearchService _locationSearchService = null!;
    private ILogger<LocationSearchService> _logger = null!;

    [TestInitialize]
    public void Setup()
    {
        _fakeLocationProvider = new FakeLocationProvider();
        _logger = NullLogger<LocationSearchService>.Instance;
        _locationSearchService = new LocationSearchService(_fakeLocationProvider, _logger);
    }

    [TestMethod]
    public async Task LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations()
    {
        // Arrange
        var searchText = "Berlin";

        // Act
        var result = await _locationSearchService.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.HasCount(1, result);
        Assert.AreEqual("Test Location", result[0].Name);
    }

    [TestMethod]
    public async Task LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations()
    {
        // Arrange
        var searchText = "10115";

        // Act
        var result = await _locationSearchService.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.HasCount(1, result);
        Assert.AreEqual("Test Location", result[0].Name);
    }

    [TestMethod]
    public async Task LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall()
    {
        // Arrange
        var searchText = "B";

        // Act
        var result = await _locationSearchService.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsEmpty(result);
        Assert.AreEqual(0, _fakeLocationProvider.CallCount);
    }

    [TestMethod]
    public async Task LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult()
    {
        // Arrange
        _fakeLocationProvider.ShouldReturnEmpty = true;
        var searchText = "NonExistentLocation";

        // Act
        var result = await _locationSearchService.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.IsEmpty(result);
    }
}