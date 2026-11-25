# S02-search-location — implementer/ui report

✅ LAYER COMPLETE — S02-search-location / ui
Files created: BlazorMAS/Components/Weather/LocationSearch.razor
Files changed: none
Migration needed: no
Build check: ✅ 0 errors after 2 builds (first: CS1503 on `@oninput` — method group takes `string`, handler now passes `e.Value as string ?? string.Empty` via lambda)
Assumptions:
- EC-01a: Hinweistext "Bitte mindestens 2 Zeichen eingeben" wird interpoliert aus `LocationSearchService.MIN_LENGTH` angezeigt, sobald nach Trim < MIN_LENGTH und die Eingabe nicht leer ist; bei leerer Eingabe wird nur die Liste geleert, kein Hinweis.
- Entscheidung 5: `WeatherServiceException` bei der Suche → leere Liste + Hinweis "Die Suche ist derzeit nicht möglich. Bitte versuchen Sie es später erneut."; kein Abbruch der Seite.
- Tastatur (UC-01 Schritt 6): ArrowDown/ArrowUp bewegen die aktive Markierung (Wrap-around), Enter wählt den markierten Vorschlag, Escape schließt die Liste; Klick auf einen Eintrag wählt ebenfalls.
- Auswahl setzt das Suchfeld auf den Ortsnamen und meldet den `Location` ausschließlich über `[Parameter] EventCallback<Location> OnLocationSelected` an den Parent (Laden in S05).
Blockers: none
Next: build-fixer

## Hinweise
- Component enthält nur Debounce (300 ms, `Task.Delay` mit CTS), Abbruch laufender Suchen (`_debounceCts?.Cancel()`/`Dispose()` vor Ersetzen), Verwerfen veralteter Antworten (`ReferenceEquals(cts, _debounceCts)`) und Rendering — Suchlogik (Trim, MIN_LENGTH, MAX_RESULTS) bleibt in `LocationSearchService`.
- Hinweis- und Fehlerzustand sind unabhängig von der Ergebnisliste (kein `else if`, das einen Fehler verdeckt).
- `@implements IDisposable`: `Dispose` bricht eine laufende Suche ab und disposed die CTS; es wird kein `.Token` einer disposed CTS gelesen.
- State-Änderung nach dem Debounce läuft über `await InvokeAsync(StateHasChanged)`.
- Render Mode: kein `@rendermode` im Component — es wird von der aufrufenden Seite (S05, `/weather` mit Interactive Server) geerbt; das Component ist bewusst keine eigene Seite.
- DI: `LocationSearchService` ist bereits in `Program.cs` registriert (S02 infrastructure, Entscheidung 4) — keine Änderung nötig.
- Projekt-Referenzen unverändert (laut Entscheidung D1 liegen alle Typen im UI-Projekt `BlazorMAS`).
