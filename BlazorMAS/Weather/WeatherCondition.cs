namespace BlazorMAS.Weather;

/// <summary>
/// Bewölkungsgrad als WMO-Wetter-Code aus Open-Meteo (decision 2). Der Rohwert eines Members ist
/// genau der WMO-Code; Codes ohne eigenes Symbol werden zu <see cref="Unknown"/>.
/// Symbol- und Text-Mapping liefert <see cref="WeatherConditionInfo"/>.
/// </summary>
public enum WeatherCondition
{
    /// <summary>WMO 0 — klarer Himmel.</summary>
    ClearSky = 0,

    /// <summary>WMO 1 — überwiegend klar.</summary>
    MainlyClear = 1,

    /// <summary>WMO 2 — teilweise bewölkt.</summary>
    PartlyCloudy = 2,

    /// <summary>WMO 3 — bedeckt.</summary>
    Overcast = 3,

    /// <summary>WMO 45 — Nebel.</summary>
    Fog = 45,

    /// <summary>WMO 48 — Reifnebel.</summary>
    RimeFog = 48,

    /// <summary>WMO 51 — leichter Nieselregen.</summary>
    LightDrizzle = 51,

    /// <summary>WMO 53 — mäßiger Nieselregen.</summary>
    Drizzle = 53,

    /// <summary>WMO 55 — dichter Nieselregen.</summary>
    DenseDrizzle = 55,

    /// <summary>WMO 56 — leichter gefrierender Nieselregen.</summary>
    LightFreezingDrizzle = 56,

    /// <summary>WMO 57 — dichter gefrierender Nieselregen.</summary>
    DenseFreezingDrizzle = 57,

    /// <summary>WMO 61 — leichter Regen.</summary>
    LightRain = 61,

    /// <summary>WMO 63 — mäßiger Regen.</summary>
    Rain = 63,

    /// <summary>WMO 65 — starker Regen.</summary>
    HeavyRain = 65,

    /// <summary>WMO 66 — leichter gefrierender Regen.</summary>
    LightFreezingRain = 66,

    /// <summary>WMO 67 — starker gefrierender Regen.</summary>
    HeavyFreezingRain = 67,

    /// <summary>WMO 71 — leichter Schneefall.</summary>
    LightSnow = 71,

    /// <summary>WMO 73 — mäßiger Schneefall.</summary>
    Snow = 73,

    /// <summary>WMO 75 — starker Schneefall.</summary>
    HeavySnow = 75,

    /// <summary>WMO 77 — Schneegriesel.</summary>
    SnowGrains = 77,

    /// <summary>WMO 80 — leichte Regenschauer.</summary>
    LightRainShowers = 80,

    /// <summary>WMO 81 — mäßige Regenschauer.</summary>
    RainShowers = 81,

    /// <summary>WMO 82 — heftige Regenschauer.</summary>
    ViolentRainShowers = 82,

    /// <summary>WMO 85 — leichte Schneeschauer.</summary>
    LightSnowShowers = 85,

    /// <summary>WMO 86 — heftige Schneeschauer.</summary>
    HeavySnowShowers = 86,

    /// <summary>WMO 95 — Gewitter.</summary>
    Thunderstorm = 95,

    /// <summary>WMO 96 — Gewitter mit leichtem Hagel.</summary>
    ThunderstormWithSlightHail = 96,

    /// <summary>WMO 99 — Gewitter mit schwerem Hagel.</summary>
    ThunderstormWithHeavyHail = 99,

    /// <summary>Nicht abbildbarer oder fehlender WMO-Code — neutrales Symbol, Text "unbekannt".</summary>
    Unknown = -1,
}

/// <summary>
/// Symbol- und Text-Mapping für <see cref="WeatherCondition"/> (UC-02, decisions 2 und 3).
/// </summary>
public static class WeatherConditionInfo
{
    /// <summary>Pfad des lokalen Fallback-Symbols, wenn kein CDN-Symbol existiert (decision 3).</summary>
    public const string FALLBACK_ICON_PATH = "/img/weather-unknown.svg";

    /// <summary>
    /// WMO-Code → <see cref="WeatherCondition"/>; jeder Code außerhalb der definierten Members
    /// wird zu <see cref="WeatherCondition.Unknown"/> (decision 2, EC-02b).
    /// </summary>
    /// <param name="wmoCode">Rohwert <c>weather_code</c> aus der Open-Meteo-Antwort.</param>
    public static WeatherCondition FromWmoCode(int wmoCode) =>
        Enum.IsDefined(typeof(WeatherCondition), wmoCode) ? (WeatherCondition)wmoCode : WeatherCondition.Unknown;

    /// <summary>
    /// Pfad des Symbols relativ zu <see cref="WeatherIcons.BASE_URL"/>; für
    /// <see cref="WeatherCondition.Unknown"/> der absolute Pfad des lokalen Fallbacks.
    /// </summary>
    public static string SymbolPath(this WeatherCondition condition) => condition switch
    {
        WeatherCondition.ClearSky or WeatherCondition.MainlyClear => "weather-sunny.svg",
        WeatherCondition.PartlyCloudy => "weather-partly-cloudy.svg",
        WeatherCondition.Overcast => "weather-cloudy.svg",
        WeatherCondition.Fog or WeatherCondition.RimeFog => "weather-fog.svg",
        WeatherCondition.LightDrizzle or WeatherCondition.Drizzle or WeatherCondition.DenseDrizzle => "weather-rainy.svg",
        WeatherCondition.LightFreezingDrizzle or WeatherCondition.DenseFreezingDrizzle => "weather-snowy-rainy.svg",
        WeatherCondition.LightRain or WeatherCondition.Rain => "weather-rainy.svg",
        WeatherCondition.HeavyRain => "weather-pouring.svg",
        WeatherCondition.LightFreezingRain or WeatherCondition.HeavyFreezingRain => "weather-snowy-rainy.svg",
        WeatherCondition.LightSnow or WeatherCondition.Snow or WeatherCondition.SnowGrains => "weather-snowy.svg",
        WeatherCondition.HeavySnow => "weather-snowy-heavy.svg",
        WeatherCondition.LightRainShowers or WeatherCondition.RainShowers => "weather-rainy.svg",
        WeatherCondition.ViolentRainShowers => "weather-pouring.svg",
        WeatherCondition.LightSnowShowers => "weather-snowy.svg",
        WeatherCondition.HeavySnowShowers => "weather-snowy-heavy.svg",
        WeatherCondition.Thunderstorm => "weather-lightning.svg",
        WeatherCondition.ThunderstormWithSlightHail or WeatherCondition.ThunderstormWithHeavyHail => "weather-lightning-rainy.svg",
        _ => FALLBACK_ICON_PATH, // auch WeatherCondition.Unknown (decision 3)
    };

    /// <summary>Kurztext zum Bewölkungsgrad; <see cref="WeatherCondition.Unknown"/> ergibt "unbekannt".</summary>
    public static string Description(this WeatherCondition condition) => condition switch
    {
        WeatherCondition.ClearSky => "klar",
        WeatherCondition.MainlyClear => "überwiegend klar",
        WeatherCondition.PartlyCloudy => "teilweise bewölkt",
        WeatherCondition.Overcast => "bedeckt",
        WeatherCondition.Fog => "Nebel",
        WeatherCondition.RimeFog => "Reifnebel",
        WeatherCondition.LightDrizzle => "leichter Nieselregen",
        WeatherCondition.Drizzle => "Nieselregen",
        WeatherCondition.DenseDrizzle => "dichter Nieselregen",
        WeatherCondition.LightFreezingDrizzle => "leichter gefrierender Nieselregen",
        WeatherCondition.DenseFreezingDrizzle => "dichter gefrierender Nieselregen",
        WeatherCondition.LightRain => "leichter Regen",
        WeatherCondition.Rain => "Regen",
        WeatherCondition.HeavyRain => "starker Regen",
        WeatherCondition.LightFreezingRain => "leichter gefrierender Regen",
        WeatherCondition.HeavyFreezingRain => "starker gefrierender Regen",
        WeatherCondition.LightSnow => "leichter Schneefall",
        WeatherCondition.Snow => "Schneefall",
        WeatherCondition.HeavySnow => "starker Schneefall",
        WeatherCondition.SnowGrains => "Schneegriesel",
        WeatherCondition.LightRainShowers => "leichte Regenschauer",
        WeatherCondition.RainShowers => "Regenschauer",
        WeatherCondition.ViolentRainShowers => "heftige Regenschauer",
        WeatherCondition.LightSnowShowers => "leichte Schneeschauer",
        WeatherCondition.HeavySnowShowers => "heftige Schneeschauer",
        WeatherCondition.Thunderstorm => "Gewitter",
        WeatherCondition.ThunderstormWithSlightHail => "Gewitter mit Hagel",
        WeatherCondition.ThunderstormWithHeavyHail => "Gewitter mit schwerem Hagel",
        _ => "unbekannt",
    };
}

/// <summary>
/// Basis-URL des SVG-Icon-Sets "Material Design Icons (Templarian)", Lizenz CC-BY 4.0, das
/// <see cref="WeatherConditionInfo.SymbolPath"/> ergänzt (decision 3, B1). Die Icons werden
/// <b>lokal self-hosted</b> ausgeliefert (SECURITY-FIX S01, DSGVO): Browser-Besucher senden
/// beim Icon-Laden sonst IP und User-Agent an das externe CDN jsDelivr. Bezogen wurden die
/// Dateien aus dem npm-Paket <c>@mdi/svg@7.4.47</c> (gepinnt, per HTTP 200 verifiziert) und
/// liegen unverändert unter <c>wwwroot/img/weather/</c> im Repository.
/// <see cref="WeatherConditionInfo.FALLBACK_ICON_PATH"/> ist ebenfalls app-relativ.
/// Attribution: Material Design Icons, https://materialdesignicons.com — CC-BY 4.0
/// (zusätzlich im UI-Footer).
/// </summary>
public static class WeatherIcons
{
    /// <summary>
    /// App-relativer Basispfad der self-hosted Icons (führender "/" = app-relativ,
    /// bestehende Konvention). <see cref="WeatherConditionInfo.SymbolPath"/> liefert die
    /// Dateinamen unverändert relativ dazu. Beim Upgrade eines Icon-Sets die Dateien unter
    /// <c>wwwroot/img/weather/</c> aus der neuen Version von <c>@mdi/svg</c> ersetzen und
    /// die Icon-Namen in <see cref="WeatherConditionInfo.SymbolPath"/> prüfen.
    /// </summary>
    public const string BASE_URL = "/img/weather/";
}
