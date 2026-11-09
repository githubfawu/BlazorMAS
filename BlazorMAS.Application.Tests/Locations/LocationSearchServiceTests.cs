using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging.Abstractions;

namespace BlazorMAS.Application.Tests.Locations;

/// <summary>
/// Hand-written fake for <see cref="ILocationProvider"/> that counts how often it is
/// called and records the last query it received (UC-01 / EC-01a / EC-01b).
/// </summary>
internal sealed class FakeLocationProvider : ILocationProvider
{
    /// <summary>Number of times <see cref="FindLocationsAsync"/> was invoked.</summary>
    public int CallCount { get; private set; }

    /// <summary>The last query passed to <see cref="FindLocationsAsync"/>.</summary>
    public LocationQuery? LastQuery { get; private set; }

    /// <summary>The locations the fake returns for any query.</summary>
    public IReadOnlyList<Location> LocationsToReturn { get; set; } = [];

    public Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        CallCount++;
        LastQuery = query;
        return Task.FromResult(LocationsToReturn);
    }
}

[TestClass]
public sealed class LocationSearchServiceTests
{
    private FakeLocationProvider _provider = null!;
    private LocationSearchService _sut = null!;

    [TestInitialize]
    public void Setup()
    {
        _provider = new FakeLocationProvider();
        _sut = new LocationSearchService(_provider, NullLogger<LocationSearchService>.Instance);
    }

    // UC-01: happy path — a place name resolves to matching locations.
    [TestMethod]
    public async Task LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations()
    {
        // Arrange
        var expected = new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin");
        _provider.LocationsToReturn = [expected];

        // Act
        var result = await _sut.SearchLocationAsync("Berlin", CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreEqual("Berlin", _provider.LastQuery?.Value);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(expected, result[0]);
    }

    // UC-01: happy path — a postal code resolves to matching locations.
    [TestMethod]
    public async Task LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations()
    {
        // Arrange
        var expected = new Location("Munich", "Bavaria", "Germany", 48.1351, 11.582, "Europe/Berlin");
        _provider.LocationsToReturn = [expected];

        // Act
        var result = await _sut.SearchLocationAsync("80331", CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreEqual("80331", _provider.LastQuery?.Value);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(expected, result[0]);
    }

    // EC-01a: query shorter than MIN_LENGTH — no provider call, empty result.
    [TestMethod]
    public async Task LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall()
    {
        // Arrange
        _provider.LocationsToReturn = [new Location("Berlin", null, "Germany", 52.52, 13.405, null)];

        // Act
        var result = await _sut.SearchLocationAsync("B", CancellationToken.None);

        // Assert
        Assert.AreEqual(0, _provider.CallCount);
        Assert.AreEqual(0, result.Count);
    }

    // EC-01b: provider returns no match — empty result (hint is rendered in S02).
    [TestMethod]
    public async Task LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult()
    {
        // Arrange
        _provider.LocationsToReturn = [];

        // Act
        var result = await _sut.SearchLocationAsync("Nowhere", CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreEqual(0, result.Count);
    }
}
