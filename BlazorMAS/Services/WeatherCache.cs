using BlazorMAS.Weather;
using Microsoft.Extensions.Caching.Memory;

namespace BlazorMAS.Services;

/// <summary>
/// Anwendungslogik für UC-03 <c>ChangeLocation</c> (Schritte 2–3): kombiniert <see cref="IMemoryCache"/>
/// und <see cref="WeatherForecastService"/> zu einem einzigen Zugriff <see cref="GetOrLoadAsync"/>.
/// Treffer im Cache werden direkt zurückgegeben, sonst lädt <see cref="WeatherForecastService"/>
/// und das Ergebnis wird für <see cref="TTL"/> gecacht (Entscheidungen 1–2).
/// <see cref="WeatherForecastService"/> selbst bleibt cache-frei.
/// </summary>
public sealed class WeatherCache
{
    /// <summary>Absolute Lebensdauer eines gecachten <see cref="WeatherForecast"/> pro Ort (Entscheidung 2).</summary>
    public static readonly TimeSpan TTL = TimeSpan.FromMinutes(10);

    private readonly IMemoryCache _cache;
    private readonly WeatherForecastService _forecasts;

    public WeatherCache(IMemoryCache cache, WeatherForecastService forecasts)
    {
        ArgumentNullException.ThrowIfNull(cache);
        ArgumentNullException.ThrowIfNull(forecasts);
        _cache = cache;
        _forecasts = forecasts;
    }

    /// <summary>
    /// Liefert die Prognose für <paramref name="location"/>: bei Cache-Treffer die gespeicherte
    /// Fassung, sonst lädt <see cref="WeatherForecastService.LoadForecastAsync"/> und das Ergebnis
    /// wird für <see cref="TTL"/> gecacht (UC-03 Schritte 2–3, Entscheidung 2).
    /// Cache-Key ist das Tuple <c>(nameof(WeatherCache), location)</c>: der Namens-Präfix
    /// hält den Schlüsselraum von anderen Nutzern der <see cref="IMemoryCache"/> getrennt,
    /// der <see cref="Location"/>-Record sorgt innerhalb davon für Value Equality (R3-11).
    /// Ein <see cref="WeatherServiceException"/> wird nie gecacht und unverändert durchgereicht,
    /// sodass "Erneut versuchen" dieselbe Methode ohne Force-Refresh erneut lädt (EC-02a, Entscheidung 3).
    /// </summary>
    /// <param name="location">Der gewählte Ort aus UC-01; dient als Cache-Key.</param>
    /// <param name="cancellationToken">Wird an <see cref="WeatherForecastService.LoadForecastAsync"/> weitergereicht.</param>
    /// <returns>Die gecachte oder frisch geladene Prognose für den Ort.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="location"/> ist <see langword="null"/>.</exception>
    /// <exception cref="WeatherServiceException">Abruffehler des Wetterdienstes — ungecacht durchgereicht (EC-02a).</exception>
    public async Task<WeatherForecast> GetOrLoadAsync(Location location, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(location);

        // UC-03 Schritt 2: Cache-Treffer direkt zurückgeben (R3-11: Namens-Präfix + Location-Record als Key).
        var cacheKey = (nameof(WeatherCache), location);
        if (_cache.TryGetValue(cacheKey, out WeatherForecast? cached) && cached is not null)
        {
            return cached;
        }

        // UC-03 Schritt 3: Fehler landen nie im Cache, weil nur der Erfolg gespeichert wird (EC-02a).
        var forecast = await _forecasts.LoadForecastAsync(location, cancellationToken);

        _cache.Set(cacheKey, forecast, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TTL,
        });

        return forecast;
    }
}
