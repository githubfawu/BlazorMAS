using BlazorMAS.Application.Locations;
using BlazorMAS.Application.Tests.Fakes;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Application.Tests.Locations;

[TestClass]
public sealed class LocationSearchServiceTests
{
    private FakeLocationProvider _provider = null!;
    private LocationSearchService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _provider = new FakeLocationProvider();
        _service = new LocationSearchService(_provider, NullLogger<LocationSearchService>.Instance);
    }

    // UC-01: Happy path with place name
    [TestMethod]
    public async Task LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations()
    {
        // Arrange
        var berlin = new Location("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");
        _provider.Result = [berlin];

        // Act
        var result = await _service.SearchLocationAsync("Berlin", CancellationToken.None);

        // Assert
        Assert.HasCount(1, result);
        Assert.AreEqual(berlin, result[0]);
        Assert.AreEqual("Berlin", _provider.LastQuery!.Value);
    }

    // UC-01: Happy path with postal code
    [TestMethod]
    public async Task LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations()
    {
        // Arrange
        var munich = new Location("München", "Bayern", "Deutschland", 48.137, 11.575, "Europe/Berlin");
        _provider.Result = [munich];

        // Act
        var result = await _service.SearchLocationAsync("80331", CancellationToken.None);

        // Assert
        Assert.HasCount(1, result);
        Assert.AreEqual(munich, result[0]);
        Assert.AreEqual("80331", _provider.LastQuery!.Value);
    }

    // EC-01a: Query shorter than 2 characters
    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    [DataRow("B")]
    [DataRow(" B ")]
    public async Task LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall(string? searchText)
    {
        // Arrange
        _provider.Result = [new Location("Berlin", null, "Deutschland", 52.52, 13.405, null)];

        // Act
        var result = await _service.SearchLocationAsync(searchText, CancellationToken.None);

        // Assert
        Assert.IsEmpty(result);
        Assert.AreEqual(0, _provider.CallCount);
    }

    // EC-01b: Provider returns no match
    [TestMethod]
    public async Task LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult()
    {
        // Arrange
        _provider.Result = [];

        // Act
        var result = await _service.SearchLocationAsync("Nowhereville", CancellationToken.None);

        // Assert
        Assert.IsEmpty(result);
        Assert.AreEqual(1, _provider.CallCount);
    }
}
