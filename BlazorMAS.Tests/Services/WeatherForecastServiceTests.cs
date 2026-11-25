using BlazorMAS.Services;
using BlazorMAS.Tests.Fakes;
using BlazorMAS.Weather;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Tests.Services;

/// <summary>
/// Tests für <see cref="WeatherForecastService"/> (S03, application-Schicht): UC-02 Schritte 2–4
/// (Mapping der parallelen <c>daily</c>-Arrays auf fünf <see cref="DailyWeather"/>, "Jetzt"-Temperatur
/// auf dem heutigen Tag) und EC-02a (Abruffehler sowie fehlende/leere/ungleiche Tageswerte →
/// <see cref="WeatherServiceException"/>). Der Abruf liegt hinter <see cref="FakeWeatherApi"/> —
/// vorgegebener Payload, kein <c>HttpMessageHandler</c>, kein Mock-Framework (Entscheidung 1).
/// </summary>
[TestClass]
public sealed class WeatherForecastServiceTests
{
    /// <summary>Datum des ersten Antwort-Tages = "heute" (UC-02 Schritt 3, Entscheidung 4).</summary>
    private static readonly DateOnly Today = new(2026, 11, 25);

    /// <summary>Fünf ISO-Datumsstrings aufsteigend ab <see cref="Today"/> (Open-Meteo, timezone=auto).</summary>
    private static readonly string[] FiveIsoDates =
    [
        "2026-11-25", "2026-11-26", "2026-11-27", "2026-11-28", "2026-11-29",
    ];

    private FakeWeatherApi _api = null!;
    private WeatherForecastService _sut = null!;
    private Location _location = null!;

    [TestInitialize]
    public void Setup()
    {
        _api = new FakeWeatherApi();
        _sut = new WeatherForecastService(_api);
        _location = new Location
        {
            Name = "Berlin",
            Country = "Deutschland",
            Latitude = 52.52,
            Longitude = 13.405,
        };
    }

    #region payload builders

    /// <summary>Eine vollständige Fünf-Tage-Antwort mit unterscheidbaren Werten je Index.</summary>
    private static OpenMeteoResponse ValidPayload() => new()
    {
        Current = new OpenMeteoCurrent { Temperature2m = 21.5 },
        Daily = ValidDaily(),
    };

    private static OpenMeteoDaily ValidDaily() => new()
    {
        Time = [.. FiveIsoDates],
        WeatherCode = [0, 1, 2, 3, 61],
        Temperature2mMax = [11.0, 12.5, 13.0, 9.5, 8.0],
        Temperature2mMin = [3.0, 4.5, 5.0, 2.5, 1.0],
        WindSpeed10mMax = [18.0, 22.5, 30.0, 12.0, 40.5],
        WindGusts10mMax = [35.0, 48.0, 62.5, 20.0, 78.0],
        UvIndexMax = [2.1, 3.4, 1.0, 0.5, 4.2],
    };

    private static OpenMeteoResponse PayloadWith(OpenMeteoDaily? daily) => new()
    {
        Current = new OpenMeteoCurrent { Temperature2m = 21.5 },
        Daily = daily,
    };

    /// <summary>
    /// Eine Antwort mit genau einem defekten Tageswert: 0 = <c>daily</c> fehlt ganz,
    /// 1–6 = leeres Array (<c>time</c>, <c>weather_code</c>, <c>temperature_2m_max</c>,
    /// <c>temperature_2m_min</c>, <c>wind_speed_10m_max</c>, <c>wind_gusts_10m_max</c>),
    /// 7 = <see langword="null"/>-Eintrag in einem Pflichtarray.
    /// </summary>
    private static OpenMeteoResponse IncompletePayload(int caseIndex)
    {
        if (caseIndex == 0)
        {
            return new OpenMeteoResponse { Current = new OpenMeteoCurrent { Temperature2m = 21.5 } };
        }

        var daily = ValidDaily();
        OpenMeteoDaily broken = caseIndex switch
        {
            1 => daily with { Time = [] },
            2 => daily with { WeatherCode = [] },
            3 => daily with { Temperature2mMax = [] },
            4 => daily with { Temperature2mMin = [] },
            5 => daily with { WindSpeed10mMax = [] },
            6 => daily with { WindGusts10mMax = [] },
            7 => daily with { Temperature2mMin = [3.0, null, 5.0, 2.5, 1.0] },
            _ => throw new ArgumentOutOfRangeException(nameof(caseIndex)),
        };
        return PayloadWith(broken);
    }

    #endregion

    // UC-02 Happy Path (Schritte 2–3): vollständige Antwort → Aggregat mit fünf Tagen
    // aufsteigend nach Datum, Ort unverändert übernommen, "Jetzt"-Temperatur nur auf Tag 0.
    [TestMethod]
    public async Task WeatherForecast_UC02_LoadWeatherForecast_WithValidLocation_ReturnsFiveDays()
    {
        // Arrange
        _api.Response = ValidPayload();

        // Act
        var forecast = await _sut.LoadForecastAsync(_location, CancellationToken.None);

        // Assert — the location is passed through unchanged, five days in ascending order
        Assert.AreEqual(1, _api.Calls.Count);
        Assert.AreEqual(_location, forecast.Location);
        Assert.AreEqual(5, forecast.Days.Count);
        for (var index = 0; index < forecast.Days.Count; index++)
        {
            Assert.AreEqual(Today.AddDays(index), forecast.Days[index].Date);
        }

        // "jetzt" (current.temperature_2m) is attached to today only — index 0, all others null
        Assert.AreEqual(21.5, forecast.Days[0].CurrentTemperatureC);
        for (var index = 1; index < forecast.Days.Count; index++)
        {
            Assert.IsNull(forecast.Days[index].CurrentTemperatureC);
        }
    }

    // UC-02 MAPPING (Entscheidung 3): parallele Arrays werden indexgenau gemappt —
    // Min/Max, Wind/Böen, UV und WeatherCondition aus dem WMO-Code; ein unbekannter
    // oder fehlender weather_code wird zu WeatherCondition.Unknown.
    [TestMethod]
    public async Task WeatherForecast_UC02_MapApiResponse_WithOpenMeteoPayload_ReturnsDailyWeatherValues()
    {
        // Arrange — index 0 carries an untranslatable code, index 2 a missing (null) code
        var daily = ValidDaily() with
        {
            WeatherCode = [999, 45, null, 95, 0],
        };
        _api.Response = PayloadWith(daily);

        // Act
        var forecast = await _sut.LoadForecastAsync(_location, CancellationToken.None);

        // Assert — every value comes from the same index of the parallel arrays
        Assert.AreEqual(5, forecast.Days.Count);
        for (var index = 0; index < forecast.Days.Count; index++)
        {
            var day = forecast.Days[index];
            Assert.AreEqual(daily.Temperature2mMin![index], day.TemperatureMinC);
            Assert.AreEqual(daily.Temperature2mMax![index], day.TemperatureMaxC);
            Assert.AreEqual(daily.WindSpeed10mMax![index], day.WindSpeedMaxKmh);
            Assert.AreEqual(daily.WindGusts10mMax![index], day.WindGustsMaxKmh);
            Assert.AreEqual(daily.UvIndexMax![index], day.UvIndexMax);
        }

        Assert.AreEqual(WeatherCondition.Unknown, forecast.Days[0].Condition);
        Assert.AreEqual(WeatherCondition.Fog, forecast.Days[1].Condition);
        Assert.AreEqual(WeatherCondition.Unknown, forecast.Days[2].Condition);
        Assert.AreEqual(WeatherCondition.Thunderstorm, forecast.Days[3].Condition);
        Assert.AreEqual(WeatherCondition.ClearSky, forecast.Days[4].Condition);
    }

    // UC-02 MAPPING (Entscheidungen 3, 4): uv_index_max fehlt komplett und
    // current.temperature_2m ist null → UvIndexMax und CurrentTemperatureC bleiben null.
    [TestMethod]
    public async Task WeatherForecast_UC02_MapApiResponse_WithMissingUvAndCurrentValues_ReturnsNullUvAndCurrent()
    {
        // Arrange
        _api.Response = new OpenMeteoResponse
        {
            Current = new OpenMeteoCurrent { Temperature2m = null },
            Daily = ValidDaily() with { UvIndexMax = null },
        };

        // Act
        var forecast = await _sut.LoadForecastAsync(_location, CancellationToken.None);

        // Assert — optional fields stay null, required fields are still mapped
        Assert.AreEqual(5, forecast.Days.Count);
        foreach (var day in forecast.Days)
        {
            Assert.IsNull(day.UvIndexMax);
        }

        Assert.IsNull(forecast.Days[0].CurrentTemperatureC);
        Assert.AreEqual(3.0, forecast.Days[0].TemperatureMinC);
        Assert.AreEqual(11.0, forecast.Days[0].TemperatureMaxC);
    }

    // EC-02a (Entscheidung 5): der Wetterdienst ist nicht erreichbar (HTTP-Fehler) →
    // WeatherServiceException, die ursprüngliche Ausnahme bleibt als InnerException erhalten.
    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenApiFails_ThrowsWeatherServiceException()
    {
        // Arrange
        _api.Error = new HttpRequestException("Der Wetterdienst ist nicht erreichbar.");

        // Act
        var exception = await Assert.ThrowsExactlyAsync<WeatherServiceException>(
            () => _sut.LoadForecastAsync(_location, CancellationToken.None));

        // Assert — no retry: exactly one call, original failure preserved
        Assert.AreEqual(1, _api.Calls.Count);
        Assert.IsInstanceOfType(exception.InnerException, typeof(HttpRequestException));
    }

    // EC-02a (Entscheidung 5): Timeout des Wetterdienstes → WeatherServiceException mit Timeout als InnerException.
    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenApiTimesOut_ThrowsWeatherServiceException()
    {
        // Arrange — the HttpClient timeout surfaces as a TaskCanceledException
        _api.Error = new TaskCanceledException("Der Zeitlimit für die Anfrage wurde überschritten.");

        // Act
        var exception = await Assert.ThrowsExactlyAsync<WeatherServiceException>(
            () => _sut.LoadForecastAsync(_location, CancellationToken.None));

        // Assert
        Assert.IsInstanceOfType(exception.InnerException, typeof(TaskCanceledException));
    }

    // EC-02a (Entscheidung 5): eine bereits abgebildete WeatherServiceException des Abrufs
    // wird unverändert durchgereicht und nicht doppelt verpackt.
    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenApiThrowsWeatherServiceException_RethrowsSameException()
    {
        // Arrange
        var original = new WeatherServiceException("Die Antwort des Wetterdienstes ist ungültig.");
        _api.Error = original;

        // Act
        var exception = await Assert.ThrowsExactlyAsync<WeatherServiceException>(
            () => _sut.LoadForecastAsync(_location, CancellationToken.None));

        // Assert
        Assert.AreSame(original, exception);
        Assert.IsNull(exception.InnerException);
    }

    // EC-02a (Entscheidung 5): echter Abbruch des Aufrufenden → der
    // OperationCanceledException wird unverändert durchgereicht und nicht in eine
    // WeatherServiceException verpackt (Durchreich-Zweig in FetchAsync).
    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenCallerCancels_RethrowsOperationCanceledException()
    {
        // Arrange — a cancelled token, the API reports the resulting cancellation
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        _api.Error = new OperationCanceledException(cts.Token);

        // Act & Assert — the caller's cancellation is not wrapped
        await Assert.ThrowsExactlyAsync<OperationCanceledException>(
            () => _sut.LoadForecastAsync(_location, cts.Token));
    }

    // EC-02a (Entscheidung 5): fehlendes oder leeres daily-Feld → WeatherServiceException,
    // bevor ein Aggregat gebaut wird.
    [DataTestMethod]
    [DataRow(0)] // daily object absent
    [DataRow(1)] // time empty
    [DataRow(2)] // weather_code empty
    [DataRow(3)] // temperature_2m_max empty
    [DataRow(4)] // temperature_2m_min empty
    [DataRow(5)] // wind_speed_10m_max empty
    [DataRow(6)] // wind_gusts_10m_max empty
    [DataRow(7)] // null entry inside a required array
    public async Task WeatherForecast_EC02a_WhenDailyFieldsAreMissing_ThrowsWeatherServiceException(int incompleteCase)
    {
        // Arrange
        _api.Response = IncompletePayload(incompleteCase);

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherServiceException>(
            () => _sut.LoadForecastAsync(_location, CancellationToken.None));
    }

    // EC-02a (Entscheidung 3): die parallelen Arrays sind unterschiedlich lang →
    // WeatherServiceException statt einer halb gemappten Tagesliste.
    [TestMethod]
    public async Task WeatherForecast_EC02a_WhenDailyArraysHaveDifferentLength_ThrowsWeatherServiceException()
    {
        // Arrange — four dates, five temperature values
        _api.Response = PayloadWith(ValidDaily() with
        {
            Time = ["2026-11-25", "2026-11-26", "2026-11-27", "2026-11-28"],
        });

        // Act & Assert
        await Assert.ThrowsExactlyAsync<WeatherServiceException>(
            () => _sut.LoadForecastAsync(_location, CancellationToken.None));
    }
}
