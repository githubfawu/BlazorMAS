using BlazorMAS.Services;
using BlazorMAS.Tests.Fakes;
using BlazorMAS.Weather;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Tests.Services;

/// <summary>
/// Tests für <see cref="WeatherCache"/> (S06, application-Schicht): UC-03 Schritte 2–3 —
/// ein Cache-Treffer darf den Wetterdienst nicht erneut treffen, und EC-02a — ein
/// <see cref="WeatherServiceException"/> wird nie gecacht, "Erneut versuchen" lädt erneut.
/// <see cref="IMemoryCache"/> ist eine echte <see cref="MemoryCache"/>-Instanz (Entscheidung 4:
/// der TTL-Ablauf nach 10 Minuten wird bewusst NICHT getestet), der Abruf liegt hinter
/// <see cref="FakeWeatherApi"/> samt Aufrufzähler — kein Mock-Framework, kein <c>HttpMessageHandler</c>.
/// </summary>
[TestClass]
public sealed class WeatherCacheTests
{
    /// <summary>Fünf ISO-Datumsstrings aufsteigend, identisch zu den WeatherForecastService-Tests (S03).</summary>
    private static readonly string[] FiveIsoDates =
    [
        "2026-11-25", "2026-11-26", "2026-11-27", "2026-11-28", "2026-11-29",
    ];

    private FakeWeatherApi _api = null!;
    private MemoryCache _cache = null!;
    private WeatherCache _sut = null!;
    private Location _location = null!;

    [TestInitialize]
    public void Setup()
    {
        _api = new FakeWeatherApi();
        _cache = new MemoryCache(new MemoryCacheOptions());
        _sut = new WeatherCache(_cache, new WeatherForecastService(_api));
        _location = new Location
        {
            Name = "Berlin",
            Country = "Deutschland",
            Latitude = 52.52,
            Longitude = 13.405,
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        _cache.Dispose();
    }

    /// <summary>Eine vollständige Fünf-Tage-Antwort (Payload wie in den WeatherForecastService-Tests).</summary>
    private static OpenMeteoResponse ValidPayload() => new()
    {
        Current = new OpenMeteoCurrent { Temperature2m = 21.5 },
        Daily = new OpenMeteoDaily
        {
            Time = [.. FiveIsoDates],
            WeatherCode = [0, 1, 2, 3, 61],
            Temperature2mMax = [11.0, 12.5, 13.0, 9.5, 8.0],
            Temperature2mMin = [3.0, 4.5, 5.0, 2.5, 1.0],
            WindSpeed10mMax = [18.0, 22.5, 30.0, 12.0, 40.5],
            WindGusts10mMax = [35.0, 48.0, 62.5, 20.0, 78.0],
            UvIndexMax = [2.1, 3.4, 1.0, 0.5, 4.2],
        },
    };

    // UC-03 Schritte 2–3 (Entscheidung 2): zweiter Zugriff auf denselben Ort kommt aus dem Cache —
    // der Wetterdienst wird genau einmal getroffen, beide Aufrufe liefern dieselbe Prognose.
    [TestMethod]
    public async Task WeatherCache_UC03_GetOrLoadAsync_WithCachedLocation_ReturnsCachedForecastWithoutSecondApiCall()
    {
        // Arrange
        _api.Response = ValidPayload();

        // Act — zweiter Zugriff mit einem wertgleichen, aber anderen Location-Instance (Record-Equality = Key)
        var first = await _sut.GetOrLoadAsync(_location, CancellationToken.None);
        var second = await _sut.GetOrLoadAsync(_location with { }, CancellationToken.None);

        // Assert — exactly one API call, and the cached forecast is returned unchanged
        Assert.AreEqual(1, _api.Calls.Count);
        Assert.AreSame(first, second);
        Assert.AreEqual(_location, second.Location);
        Assert.AreEqual(5, second.Days.Count);
    }

    // UC-03 (R3-01): zwei verschiedene Orte sind zwei Cache-Einträge — der zweite Ort wird geladen,
    // die Prognosen sind verschieden und gehören zu den jeweiligen Orten (Tuple-Key mit Location-Record).
    [TestMethod]
    public async Task WeatherCache_UC03_GetOrLoadAsync_WithDifferentLocation_LoadsNewForecast()
    {
        // Arrange — a second, clearly different location
        var other = new Location
        {
            Name = "Hamburg",
            Country = "Deutschland",
            Latitude = 53.5511,
            Longitude = 9.9937,
        };
        _api.Response = ValidPayload();

        // Act — load both locations in sequence
        var first = await _sut.GetOrLoadAsync(_location, CancellationToken.None);
        var second = await _sut.GetOrLoadAsync(other, CancellationToken.None);

        // Assert — the API was reached once per location, each forecast belongs to its own location
        Assert.AreEqual(2, _api.Calls.Count);
        Assert.AreEqual(_location, _api.Calls[0]);
        Assert.AreEqual(other, _api.Calls[1]);
        Assert.AreEqual(_location, first.Location);
        Assert.AreEqual(other, second.Location);
        Assert.AreNotSame(first, second);
    }

    // EC-02a (Entscheidung 3): ein Fehler landet nie im Cache — der erste Aufruf wirft,
    // "Erneut versuchen" (dieselbe Methode, kein Force-Refresh) trifft die API erneut und succeeds.
    [TestMethod]
    public async Task WeatherCache_EC02a_WhenLoadFails_DoesNotCacheAndRetryHitsApi()
    {
        // Arrange — first call fails at the weather service
        _api.Error = new HttpRequestException("Wetterdienst nicht erreichbar.");

        // Act & Assert — the failure is surfaced unchanged and nothing is cached
        await Assert.ThrowsExactlyAsync<WeatherServiceException>(
            () => _sut.GetOrLoadAsync(_location, CancellationToken.None));
        Assert.AreEqual(1, _api.Calls.Count);

        // Act — retry: same method, no force-refresh parameter; the API is reached again
        _api.Error = null;
        _api.Response = ValidPayload();
        var retry = await _sut.GetOrLoadAsync(_location, CancellationToken.None);

        // Assert — the retry hits the API a second time and succeeds
        Assert.AreEqual(2, _api.Calls.Count);
        Assert.AreEqual(_location, retry.Location);
        Assert.AreEqual(5, retry.Days.Count);
    }
}
