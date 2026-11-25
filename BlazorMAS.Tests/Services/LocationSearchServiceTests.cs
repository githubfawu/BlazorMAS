using BlazorMAS.Services;
using BlazorMAS.Tests.Fakes;
using BlazorMAS.Weather;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Tests.Services;

/// <summary>
/// Tests für <see cref="LocationSearchService"/> (S02, application-Schicht):
/// UC-01 Schritt 2 + 5 (Normalisieren, Begrenzung auf <see cref="LocationSearchService.MAX_RESULTS"/>)
/// und EC-01a (zu kurze Eingabe → leere Liste, kein Aufruf des Suchdienstes).
/// </summary>
[TestClass]
public sealed class LocationSearchServiceTests
{
    private FakeGeocodingService _geocoding = null!;
    private LocationSearchService _sut = null!;

    [TestInitialize]
    public void Setup()
    {
        _geocoding = new FakeGeocodingService();
        _sut = new LocationSearchService(_geocoding);
    }

    private static Location CreateLocation(string name, double latitude, double longitude) => new()
    {
        Name = name,
        Country = "Deutschland",
        Latitude = latitude,
        Longitude = longitude,
    };

    // UC-01 Schritt 2 + 5: gültige Eingabe → Vorschlagsliste, getrimmt weitergereicht,
    // höchstens MAX_RESULTS Treffer in Reihenfolge des Suchdienstes.
    [TestMethod]
    public async Task Location_UC01_SearchLocation_WithValidName_ReturnsCandidateList()
    {
        // Arrange — the geocoding port reports 12 hits, i.e. more than MAX_RESULTS
        var hits = Enumerable
            .Range(1, LocationSearchService.MAX_RESULTS + 2)
            .Select(i => CreateLocation($"Ort {i}", 50.0 + i, 10.0 + i))
            .ToList();
        _geocoding.Results = hits;

        // Act
        var candidates = await _sut.SearchAsync("  Berlin  ", CancellationToken.None);

        // Assert — trimmed query is delegated, result list is bounded to MAX_RESULTS
        Assert.AreEqual(1, _geocoding.Queries.Count);
        Assert.AreEqual("Berlin", _geocoding.Queries[0]);
        Assert.AreEqual(LocationSearchService.MAX_RESULTS, candidates.Count);
        Assert.AreEqual("Ort 1", candidates[0].Name);
        Assert.AreEqual("Ort 10", candidates[LocationSearchService.MAX_RESULTS - 1].Name);
    }

    // EC-01a: Eingabe kürzer als MIN_LENGTH (nach Trim, inkl. null/Leerzeichen)
    // → leere Liste und der Suchdienst wird nicht aufgerufen.
    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(" B")]
    [DataRow("1")]
    public async Task Location_EC01a_WhenQueryTooShort_GeocodingFakeIsNotCalled(string? input)
    {
        // Arrange — hits are available, but must never be fetched for a too-short query
        _geocoding.Results = [CreateLocation("Berlin", 52.52, 13.405)];

        // Act
        var candidates = await _sut.SearchAsync(input, CancellationToken.None);

        // Assert
        Assert.AreEqual(0, candidates.Count);
        Assert.IsFalse(_geocoding.WasCalled);
        Assert.AreEqual(0, _geocoding.Queries.Count);
    }
}
