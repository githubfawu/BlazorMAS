using System.Net;
using System.Threading.RateLimiting;
using BlazorMAS.Services;
using BlazorMAS.Weather;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BlazorMAS.Tests.Services;

/// <summary>
/// Tests für <see cref="RateLimitedHandler"/> (S02, security-Schicht): EC-02a — ohne freies
/// Permit wirft der Handler sofort eine <see cref="WeatherServiceException"/>, ohne dass die
/// Anfrage ins Netz geht; UC-02 — mit freiem Permit wird die Anfrage genau einmal an den
/// inneren Handler weitergereicht und dessen Antwort unverändert zurückgegeben.
/// <para>
/// <see cref="RateLimitedHandler.Limiter"/> ist statisch und damit testlauf-global. Ein
/// <see cref="System.Threading.RateLimiting.FixedWindowRateLimiter"/> gibt verbrauchte Permits
/// beim Dispose eines Leases NICHT zurück, sie werden erst mit dem Fenster neu aufgefüllt.
/// Deshalb arbeitet jeder Test relativ zum aktuellen Zählerstand: EC-02a erschöpft den Limiter
/// selbst (durch Acquiren bis zur Ablehnung), UC-02 prüft die Verfügbarkeit über
/// <c>GetStatistics()</c> (verbraucht kein Permit) und wartet notfalls auf das Rollen des
/// Fensters. Damit sind beide Tests in jeder Reihenfolge grün. Als Double dient ein
/// hand-geschriebener <see cref="CountingInnerHandler"/> — kein Netzwerk, kein Mock-Framework.
/// </para>
/// </summary>
[TestClass]
public sealed class RateLimitedHandlerTests
{
    /// <summary>
    /// Anzahl der 1-Sekunden-Intervalle, die auf das Rollen des Zählfensters gewartet wird
    /// (<see cref="RateLimitedHandler.WINDOW"/> = 1 Minute, plus Puffer).
    /// </summary>
    private const int RolloverPolls = 65;

    /// <summary>Vom Test gehaltene Leases; werden in <see cref="Cleanup"/> entsorgt.</summary>
    private readonly List<RateLimitLease> _heldLeases = [];

    /// <summary>Innerer Handler mit Aufrufzähler — ersetzt das Netzwerk.</summary>
    private CountingInnerHandler _inner = null!;

    [TestInitialize]
    public void Setup()
    {
        _inner = new CountingInnerHandler();
    }

    [TestCleanup]
    public void Cleanup()
    {
        foreach (RateLimitLease lease in _heldLeases)
        {
            lease.Dispose();
        }

        _heldLeases.Clear();
    }

    /// <summary>
    /// Zieht Permits des statischen Limiters und hält die Leases fest, bis eine Acquire-Anfrage
    /// abgelehnt wird. Danach ist der Limiter garantiert erschöpft — unabhängig davon, wie viele
    /// Permits frühere Tests bereits verbraucht haben (bei 0 freien Permits sind das null Leases).
    /// </summary>
    private void ExhaustLimiter()
    {
        while (true)
        {
            RateLimitLease lease = RateLimitedHandler.Limiter.AttemptAcquire();
            if (!lease.IsAcquired)
            {
                lease.Dispose();
                return;
            }

            _heldLeases.Add(lease);
        }
    }

    /// <summary>
    /// Stellt sicher, dass mindestens ein Permit frei ist. Die Statistik liest den Zählerstand,
    /// ohne ein Permit zu verbrauchen; ist der Limiter erschöpft, wird auf das Rollen des
    /// Fensters gewartet.
    /// </summary>
    private static long AvailablePermits() =>
        RateLimitedHandler.Limiter.GetStatistics()?.CurrentAvailablePermits ?? 0;

    private static async Task EnsurePermitAvailableAsync()
    {
        for (int poll = 0; poll < RolloverPolls && AvailablePermits() < 1; poll++)
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
        }

        Assert.IsTrue(AvailablePermits() >= 1, $"Nach {RolloverPolls}s ist kein Permit des statischen Limiters frei.");
    }

    /// <summary>Ein <see cref="RateLimitedHandler"/>, dessen Pipeline auf <see cref="_inner"/> zeigt.</summary>
    private RateLimitedHandler CreateHandlerWithInner() => new() { InnerHandler = _inner };

    private static HttpRequestMessage CreateRequest() =>
        new(HttpMethod.Get, "https://api.open-meteo.com/v1/forecast?latitude=52.52&longitude=13.405");

    // UC-02: mit freiem Permit geht die Anfrage genau einmal durch den Handler nach außen und
    // die Antwort des inneren Handlers wird unverändert durchgereicht.
    [TestMethod]
    public async Task RateLimitedHandler_UC02_WhenPermitAvailable_CallsInnerHandlerAndReturnsResponse()
    {
        // Arrange
        await EnsurePermitAvailableAsync();
        using RateLimitedHandler handler = CreateHandlerWithInner();
        using var invoker = new HttpMessageInvoker(handler);
        using HttpRequestMessage request = CreateRequest();

        // Act
        using HttpResponseMessage response = await invoker.SendAsync(request, CancellationToken.None);

        // Assert
        Assert.AreEqual(1, _inner.CallCount);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("pong", await response.Content.ReadAsStringAsync());
    }

    // EC-02a (Entscheidung 5): erschöpftes Kontingent lehnt sofort mit WeatherServiceException ab —
    // ohne Warten (QueueLimit = 0) und ohne dass die Anfrage ins Netz geht.
    [TestMethod]
    public async Task RateLimitedHandler_EC02a_WhenLimiterExhausted_ThrowsWeatherServiceExceptionWithoutInnerCall()
    {
        // Arrange
        ExhaustLimiter();
        using RateLimitedHandler handler = CreateHandlerWithInner();
        using var invoker = new HttpMessageInvoker(handler);
        using HttpRequestMessage request = CreateRequest();

        // Act
        WeatherServiceException ex = await Assert.ThrowsExactlyAsync<WeatherServiceException>(
            () => invoker.SendAsync(request, CancellationToken.None));

        // Assert
        Assert.AreEqual(RateLimitedHandler.REJECTED_MESSAGE, ex.Message);
        Assert.AreEqual(0, _inner.CallCount);
    }

    /// <summary>
    /// Hand-geschriebener innerer Handler: zählt Aufrufe und antwortet statisch mit 200/"pong" —
    /// kein echter HTTP-Aufruf, kein Mock-Framework.
    /// </summary>
    private sealed class CountingInnerHandler : HttpMessageHandler
    {
        /// <summary>Anzahl der Durchreichungen durch <see cref="RateLimitedHandler"/>.</summary>
        public int CallCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("pong"),
            });
        }
    }
}
