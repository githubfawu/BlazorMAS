using BlazorMAS.Application.Locations;
using BlazorMAS.Domain.Locations;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Application.Tests.Locations;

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

    // UC-01: Happy path — a place name resolves to matching locations.
    [TestMethod]
    public async Task LocationSearch_UC01_WithPlaceName_ReturnsMatchingLocations()
    {
        // Arrange
        var expected = new[] { new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin") };
        _provider.Result = expected;

        // Act
        var result = await _sut.SearchLocationAsync("Berlin", CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreEqual("Berlin", _provider.LastQuery?.Value);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(expected[0], result[0]);
    }

    // UC-01: Happy path — a postal code resolves to matching locations.
    [TestMethod]
    public async Task LocationSearch_UC01_WithPostalCode_ReturnsMatchingLocations()
    {
        // Arrange
        var expected = new[] { new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin") };
        _provider.Result = expected;

        // Act
        var result = await _sut.SearchLocationAsync("10115", CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreEqual("10115", _provider.LastQuery?.Value);
        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(expected[0], result[0]);
    }

    // EC-01a: Query shorter than MIN_LENGTH — no provider call, empty result.
    [TestMethod]
    public async Task LocationSearch_EC01a_WhenQueryTooShort_ReturnsEmptyWithoutProviderCall()
    {
        // Arrange
        _provider.Result = [new Location("Berlin", "Berlin", "Germany", 52.52, 13.405, "Europe/Berlin")];

        // Act
        var result = await _sut.SearchLocationAsync("B", CancellationToken.None);

        // Assert
        Assert.AreEqual(0, _provider.CallCount);
        Assert.IsNull(_provider.LastQuery);
        Assert.AreEqual(0, result.Count);
    }

    // EC-01b: Provider finds no match — provider is called, empty result returned.
    [TestMethod]
    public async Task LocationSearch_EC01b_WhenNoMatch_ReturnsEmptyResult()
    {
        // Arrange
        _provider.Result = [];

        // Act
        var result = await _sut.SearchLocationAsync("XyzzyNonexistent", CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _provider.CallCount);
        Assert.AreEqual(0, result.Count);
    }
}

/// <summary>
/// Hand-written fake for <see cref="ILocationProvider"/> that records how often it was
/// called and with which query, and returns a configurable result.
/// </summary>
internal sealed class FakeLocationProvider : ILocationProvider
{
    /// <summary>The locations returned by <see cref="FindLocationsAsync"/>.</summary>
    public IReadOnlyList<Location> Result { get; set; } = [];

    /// <summary>Number of times <see cref="FindLocationsAsync"/> was invoked.</summary>
    public int CallCount { get; private set; }

    /// <summary>The last query the provider received, or <see langword="null"/> if never called.</summary>
    public LocationQuery? LastQuery { get; private set; }

    public Task<IReadOnlyList<Location>> FindLocationsAsync(LocationQuery query, CancellationToken cancellationToken)
    {
        CallCount++;
        LastQuery = query;
        return Task.FromResult(Result);
    }
}
