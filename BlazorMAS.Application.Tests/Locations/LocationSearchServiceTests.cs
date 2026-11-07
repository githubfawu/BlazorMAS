using BlazorMAS.Application.Locations;
using BlazorMAS.Application.Tests.Fakes;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Application.Tests.Locations;

/// <summary>
/// UC-01 SearchLocation and its edge cases EC-01a / EC-01b against <see cref="LocationSearchService"/>.
/// </summary>
[TestClass]
public sealed class LocationSearchServiceTests
{
    private static readonly Location Berlin = new("Berlin", "Berlin", "Deutschland", 52.52, 13.405, "Europe/Berlin");
    private static readonly Location Potsdam = new("Potsdam", "Brandenburg", "Deutschland", 52.3906, 13.0645, "Europe/Berlin");

    private FakeLocationProvider _provider = null!;
    private LocationSearchService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _provider = new FakeLocationProvider();
        _service = new LocationSearchService(_provider, NullLogger<LocationSearchService>.Instance);
    }

    // UC-01: place name search returns the provider's locations.
    [TestMethod]
    public async Task LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations()
    {
        // Arrange
        _provider.Results.AddRange([Berlin, Potsdam]);

        // Act
        var result = await _service.SearchLocationAsync("Berlin", CancellationToken.None);

        // Assert
        Assert.HasCount(2, result);
        Assert.AreEqual(Berlin, result[0]);
        Assert.AreEqual(Potsdam, result[1]);
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreEqual("Berlin", _provider.Queries[0].Value);
    }

    // UC-01: a postal code is just another search text and reaches the provider unchanged.
    [TestMethod]
    public async Task LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations()
    {
        // Arrange
        _provider.Results.Add(Berlin);

        // Act
        var result = await _service.SearchLocationAsync("10115", CancellationToken.None);

        // Assert
        Assert.HasCount(1, result);
        Assert.AreEqual(Berlin, result[0]);
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreEqual("10115", _provider.Queries[0].Value);
    }

    // EC-01a: fewer than two characters must not reach the provider.
    [TestMethod]
    public async Task LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall()
    {
        // Arrange
        _provider.Results.Add(Berlin);

        // Act
        var result = await _service.SearchLocationAsync("B", CancellationToken.None);

        // Assert
        Assert.IsEmpty(result);
        Assert.AreEqual(0, _provider.CallCount);
    }

    // EC-01b: the provider finding no match is an empty result, not an error.
    [TestMethod]
    public async Task LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult()
    {
        // Arrange — the fake provider has no results.

        // Act
        var result = await _service.SearchLocationAsync("Xylophonium", CancellationToken.None);

        // Assert
        Assert.IsEmpty(result);
        Assert.AreEqual(1, _provider.CallCount);
    }
}
