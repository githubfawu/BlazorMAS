namespace BlazorMAS.Weather;

/// <summary>
/// Ein vom Nutzer gesuchter Ort (Ort, Region, Land, optional PLZ) mit seinen Koordinaten.
/// Dient als Suchergebnis von UC-01 und — wegen Value Equality — später als Cache-Key für Prognosen.
/// </summary>
public sealed record Location
{
    /// <summary>Vom Dienst gemeldeter Ortsname.</summary>
    public required string Name { get; init; }

    /// <summary>Optionale verwaltende Region (z. B. Regierungsbezirk, Bundesland).</summary>
    public string? Region { get; init; }

    /// <summary>Optionales Land, wie der Suchdienst es zurückgibt.</summary>
    public string? Country { get; init; }

    /// <summary>Optionale Postleitzahl, falls der Suchdienst sie liefert.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Breitengrad in Dezimalgrad (WGS84).</summary>
    public required double Latitude { get; init; }

    /// <summary>Längengrad in Dezimalgrad (WGS84).</summary>
    public required double Longitude { get; init; }
}
