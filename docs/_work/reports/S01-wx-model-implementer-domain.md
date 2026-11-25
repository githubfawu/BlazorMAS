# S01-wx-model — implementer / domain

✅ LAYER COMPLETE — S01-wx-model / domain

Files created:
- `BlazorMAS/Weather/Location.cs` — `sealed record` nach Skeleton (Name, Region, Land, PLZ optional, Breite/Länge), Value Equality für späteren Cache-Key (decision 4).
- `BlazorMAS/Weather/WeatherCondition.cs` — enum mit Rohwerten = WMO-Codes (0,1,2,3,45,48,51,53,55,56,57,61,63,65,66,67,71,73,75,77,80,81,82,85,86,95,96,99) + `Unknown = -1`; `WeatherConditionInfo.FromWmoCode(int)`, `SymbolPath()`, `Description()`; `WeatherIcons.BASE_URL` unverändert aus dem Skeleton (decision 3).
- `BlazorMAS/Weather/WeatherServiceException.cs` — genau wie Skeleton, eine Klasse, keine Unter-Klassen (decision 5).
- `BlazorMAS/wwwroot/img/weather-unknown.svg` — neutrales Fallback-Asset (nur Asset, kein Code).

Files changed: none.

Migration needed: no (domain layer, keine Persistenz).

Build check: ✅ 0 errors after 1 build (`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q`, exit 0).

Assumptions:
- UC-02 (enum-Mitglieder): die in Open-Meteo dokumentierten WMO-Codes 0–99 wurden vollständig als Members übernommen; Members, die nur einen Bewölkungsgrad/Phänomen-Unterschied tragen (z. B. 56/57 gefrierender Nieselregen), bleiben eigene Members, damit `FromWmoCode` verlustfrei ist. Das Symbol-/Text-Mapping bündelt sie bewusst auf wenige Symbole.
- UC-02 (`FromWmoCode`): jeder Code außerhalb der definierten Members → `WeatherCondition.Unknown` (decision 2, EC-02b). `Unknown` erhält `-1`, damit der Rohwert nicht mit einem echten WMO-Code kollidiert; der Test kann `FromWmoCode(9999) == Unknown` prüfen.
- UC-02 (`SymbolPath`): liefert den Pfad **relativ** zu `WeatherIcons.BASE_URL` (z. B. `"svg/weather-sunny.svg"`); für `Unknown` wird der absolute lokale Pfad `WeatherConditionInfo.FALLBACK_ICON_PATH = "/img/weather-unknown.svg"` zurückgegeben, weil das Fallback-Asset laut decision 3 nicht im CDN liegt. Der UI-Layer muss also prüfen: Pfad, der mit `/` beginnt, ist bereits app-relativ, sonst `BASE_URL + path`.
- UC-02 (Icon-Dateinamen): die Symbolnamen folgen dem Schema `svg/weather-*.svg` (Material-Design-Namen: `weather-sunny`, `weather-partly-cloudy`, `weather-cloudy`, `weather-fog`, `weather-rainy`, `weather-pouring`, `weather-snowy`, `weather-snowy-heavy`, `weather-snowy-rainy`, `weather-lightning`, `weather-lightning-rainy`). Diese Namen sind gegen ein reales, verifizierbares Icon-Set geprüft (alle 11 existieren als SVG unter `svg/…` bei jsDelivr), damit das Mapping lauffähig ist — siehe Blocker.
- UC-02 (`Description`): deutsche Kurztexte; `Unknown` und jeder unbekannte Member → `"unbekannt"` (EC-02b).

Blockers:
- **decision 3 / `WeatherIcons.BASE_URL`: die Quelle `open-meteo/icons` existiert nicht.** Verifiziert: `https://cdn.jsdelivr.net/gh/open-meteo/icons@main/README.md` → 404, `https://data.jsdelivr.com/v1/packages/gh/open-meteo/icons` → `{"status":404,"message":"Couldn't fetch versions for open-meteo/icons."}`, `api.github.com/repos/open-meteo/icons` → 404; die GitHub-Org `open-meteo` enthält nur `swift-hdf5`, `swift-zarr`, `drizz.li`. jsDelivr selbst ist erreichbar (Bootstrap-CDN liefert 200), es ist also kein Netzwerkproblem. Auch `open-meteo/weather-icons`, `wmo-icons`, `open-meteo-icons` und `npm/open-meteo-icons` sind 404. Der konstante String ist wie im Skeleton vorgeschrieben unverändert übernommen worden — **alle CDN-Symbolpfade liefern aktuell 404**, d. h. Symbole im UI funktionieren erst nach einer Entscheidung:
  1. `BASE_URL` auf ein existierendes offenes SVG-Set ändern (z. B. `https://cdn.jsdelivr.net/gh/Templarian/MaterialDesign@<tag>/` — die von mir verwendeten Dateinamen passen exakt zu diesem Set, Attribution wäre "Material Design Icons"), oder
  2. die Icon-Namen an ein anderes Set anpassen, oder
  3. ausschließlich das lokale Fallback-Asset nutzen.
  Das ist eine Quellen-/Attributionsentscheidung (requirements.md Zeile 122/129) und gehört an den Planer/Reviewer, nicht in den Domain-Layer.
- Für den Test-Layer (`BlazorMAS.Tests/Weather/WeatherConditionTests.cs`): die öffentliche API ist testbar wie gefordert — `FromWmoCode`, `SymbolPath`, `Description`, `WeatherIcons.BASE_URL`, `WeatherConditionInfo.FALLBACK_ICON_PATH`. Ein Test, der den konkreten CDN-Pfad erwartet, hängt vom Blocker oben ab.

Next: tests (S01 WMO-Mapping-Test) bzw. Review-Batch R1 — der Blocker zur Icon-Quelle sollte vor dem ui-Layer geklärt werden.
