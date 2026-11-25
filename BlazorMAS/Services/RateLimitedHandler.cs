using System.Threading.RateLimiting;
using BlazorMAS.Weather;

namespace BlazorMAS.Services;

/// <summary>
/// Globaler Rate-Limiter für alle ausgehenden Open-Meteo-Aufrufe (beide benannten
/// HttpClients: <see cref="GeocodingService"/> und <see cref="OpenMeteoWeatherApi"/>).
/// SECURITY: review required — die Wetterseite ist anonym erreichbar, jeder Circuit kann
/// unbegrenzt Requests an <c>api.open-meteo.com</c> / <c>geocoding-api.open-meteo.com</c>
/// von der Server-IP auslösen. Open-Meteo drosselt im Freikontingent bei etwa 600 Calls/min
/// pro IP; fällt das Kontingent weg, versagt das Feature für alle Nutzer
/// (DoS / Insecure Design, OWASP A06). Der Limiter kappt die eigene Aufrufrate
/// prozessweit unter dieses Kontingent.
/// <para>
/// Der <see cref="FixedWindowRateLimiter"/> ist als <see cref="Limiter"/> eine statische,
/// prozessweite Instanz und damit über alle HttpClient-Instanzen der Factory hinweg identisch.
/// Der Handler selbst muss <c>AddHttpClient</c>/<c>AddHttpMessageHandler</c> pro Pipeline neu
/// aufgebaut werden: <see cref="IHttpClientFactory"/> verwirft wiederverwendete
/// <see cref="DelegatingHandler"/>-Instanzen ("DelegatingHandler instances ... must not be
/// reused or cached"), darf also nicht als Singleton registriert werden. Die Begrenzung liegt
/// vollständig im geteilten Limiter, nicht im Handler.
/// </para>
/// <para>
/// Ohne freies Permit wird sofort abgelehnt — es wird nicht gewartet, damit ein überlasteter
/// Dienst die UI nicht blockiert. <see cref="RateLimiter"/> kennt kein nicht-blockierendes
/// Async-Acquire; <see cref="RateLimiter.AttemptAcquire(int)"/> ist die sofort entscheidende
/// Variante (kein Warten, kein Timeout).
/// </para>
/// </summary>
public sealed class RateLimitedHandler : DelegatingHandler
{
    /// <summary>Anzahl erlaubter ausgehender Open-Meteo-Aufrufe pro Fenster (unter dem Freikontingent von ~600/min).</summary>
    public const int PERMIT_LIMIT = 500;

    /// <summary>Länge des Zählfensters; entspricht dem minütlichen Kontingent des Anbieters.</summary>
    public static readonly TimeSpan WINDOW = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Prozessweiter Limiter, geteilt von allen Handler- und HttpClient-Instanzen.
    /// <see cref="FixedWindowRateLimiter"/> ist thread-sicher; die statische Instanz ist der
    /// einzige Ort, an dem Zählerstände existieren. <see cref="DelegatingHandler"/> besitzt
    /// keinen Sync-Dispose-Pfad, deshalb wird das Objekt beim Herunterfahren des Hosts
    /// entsorgt (siehe Program.cs).
    /// </summary>
    public static readonly FixedWindowRateLimiter Limiter = new(new FixedWindowRateLimiterOptions
    {
        PermitLimit = PERMIT_LIMIT,
        Window = WINDOW,
        QueueLimit = 0,
    });

    /// <summary>Ablehnungstext bei erschöpftem Kontingent; erscheint in der Fehlermeldung der Wetterseite.</summary>
    public const string REJECTED_MESSAGE = "Zu viele Wetteranfragen. Bitte in einer Minute erneut versuchen.";

    /// <inheritdoc />
    /// <remarks>
    /// Vor jedem Weiterreichen wird ein Permit gezogen; ohne Permit folgt eine
    /// <see cref="WeatherServiceException"/> (Entscheidung 5), ohne dass die Anfrage
    /// ins Netz geht. Ein Abbruch des Aufrufenden wird nicht abgefangen und bleibt
    /// <see cref="OperationCanceledException"/>.
    /// </remarks>
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // SECURITY: review required — Kontingentschutz vor jeder ausgehenden Anfrage an open-meteo.com.
        using RateLimitLease lease = Limiter.AttemptAcquire();
        if (!lease.IsAcquired)
        {
            throw new WeatherServiceException(REJECTED_MESSAGE);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
