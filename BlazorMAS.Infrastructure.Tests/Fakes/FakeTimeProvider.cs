namespace BlazorMAS.Infrastructure.Tests.Fakes;

/// <summary>
/// Hand-written <see cref="TimeProvider"/> with a settable <see cref="UtcNow"/> so tests
/// control the clock (S07 decision 3: freshness of a cache entry is decided via the
/// injected <see cref="TimeProvider"/>, which makes EC-02d testable).
/// </summary>
internal sealed class FakeTimeProvider : TimeProvider
{
    /// <summary>The current time reported by <see cref="GetUtcNow"/>.</summary>
    public DateTimeOffset UtcNow { get; set; } = new(2026, 11, 7, 12, 0, 0, TimeSpan.Zero);

    /// <summary>Moves the fake clock forward by <paramref name="delta"/>.</summary>
    /// <param name="delta">The amount of time to advance.</param>
    public void Advance(TimeSpan delta) => UtcNow += delta;

    /// <inheritdoc />
    public override DateTimeOffset GetUtcNow() => UtcNow;
}
