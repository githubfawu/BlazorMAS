# S01-wx-model — implementer / domain — mode=fix

✅ LAYER COMPLETE — S01-wx-model / domain (mode=fix)
Files created: none
Files changed: BlazorMAS/Weather/WeatherCondition.cs
Migration needed: no
Build check: ✅ 0 errors after 1 build (`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q`, exit code 0)
Assumptions: none
Issues:
- B1: fixed — `WeatherIcons.BASE_URL` now `https://cdn.jsdelivr.net/gh/Templarian/MaterialDesign@latest/svg/`. XML-Doc der Klasse auf "Material Design Icons (Templarian), CC-BY 4.0" umgestellt plus Attribution-Zeile (https://materialdesignicons.com). Icon-Namen in `SymbolPath` unverändert gelassen (weather-sunny, weather-partly-cloudy, weather-cloudy, weather-fog, weather-rainy, weather-pouring, weather-snowy, weather-snowy-heavy, weather-snowy-rainy, weather-lightning, weather-lightning-rainy).
Blockers:
- B1-Folge (nicht von mir geändert, da außerhalb des Fix-Auftrags): `SymbolPath` liefert Pfade **mit** `svg/`-Präfix (z. B. `"svg/weather-sunny.svg"`). Zusammen mit der bestätigten `BASE_URL` (`.../MaterialDesign@latest/svg/`) entsteht `.../svg/svg/weather-sunny.svg` → 404. Eine der beiden Stellen muss angepasst werden:
  - Option A: `BASE_URL = "https://cdn.jsdelivr.net/gh/Templarian/MaterialDesign@latest/"` (dann passt der bestehende `svg/`-Präfix), oder
  - Option B: `BASE_URL` wie bestätigt lassen und in `SymbolPath` das `svg/`-Präfix entfernen (beide Dateien-Anteile liegen in `BlazorMAS/Weather/WeatherCondition.cs`).
  Das Skeleton in `docs/_work/slices/S01-wx-model.md` (Zeile 58) und Entscheidung 3 (Zeile 15) nennen weiterhin `open-meteo/icons` — Dokumentationspflege liegt beim Planner/Documenter, nicht bei mir.
Next: build-fixer (bzw. Entscheidung zu B1-Folge vor dem nächsten Gate)

---

# S01-wx-model — implementer / domain — mode=fix (B1a)

✅ LAYER COMPLETE — S01-wx-model / domain (mode=fix)
Files created: none
Files changed: BlazorMAS/Weather/WeatherCondition.cs
Migration needed: no
Build check: ✅ 0 errors after 1 build (`dotnet build BlazorMAS/BlazorMAS.csproj -nologo -v q`, exit code 0)
Assumptions: none
Issues:
- B1a: fixed — in `WeatherConditionInfo.SymbolPath` das `svg/`-Präfix aus allen 17 CDN-Pfaden entfernt (z. B. `"weather-sunny.svg"`), sodass die Pfade relativ zu `WeatherIcons.BASE_URL = https://cdn.jsdelivr.net/gh/Templarian/MaterialDesign@latest/svg/` korrekt sind. `FALLBACK_ICON_PATH` (`/img/weather-unknown.svg`, führendes `/`) und die `_`-Fallback-Arm unverändert; die Konvention "führendes `/` = app-relativ, sonst an `BASE_URL` anhängen" bleibt bestehen. XML-Doc von `SymbolPath` und `WeatherIcons` war bereits auf "relativ zu `BASE_URL`" bzw. "ergänzt `SymbolPath`" formuliert und bedurfte keiner Änderung. Keine Testdatei referenziert die `svg/`-Präfixe (`grep` über `BlazorMAS.Tests/**` leer), dadurch keine Testanpassung nötig.
Blockers: none
Next: build-fixer
