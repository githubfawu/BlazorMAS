# S02-search-location — implementer ui (mode=fix, review batch R1)

✅ LAYER COMPLETE — S02-search-location / ui (mode=fix)
Files changed: `BlazorMAS/Components/Weather/LocationSearch.razor`
Build check: ✅ 0 errors after 1 build (`dotnet build BlazorMAS/BlazorMAS.csproj`)

## Issues
- R1-01: fixed — `OnInputAsync` zerlegt in `TryHandleTooShortInput(string value)` (Trim/MIN_LENGTH/`_notice`, EC-01a) und `RunDebouncedSearchAsync(string value, CancellationTokenSource cts)` (Delay 300 ms + `SearchAsync` + Stale-Check via `ReferenceEquals` + `OperationCanceledException`/`WeatherServiceException`-Blöcke). `OnInputAsync` behält Reset von `_query`/`_notice`/`_activeIndex` + CTS-Erneuerung und ruft danach `InvokeAsync(StateHasChanged)` — Reihenfolge und Verhalten identisch.
- R1-02: fixed — ArrowDown/ArrowUp auf je einen Aufruf von `MoveActiveIndex(int delta)` reduziert; Wrap-around (down: `(_activeIndex + 1) % count`, up: `_activeIndex <= 0 ? count - 1 : _activeIndex - 1`) unverändert übernommen. Enter/Escape-Cases unverändert.

Reine Refactorings — keine Verhaltensänderungen, keine neuen Features, keine Änderungen an anderen Dateien oder Schichten.

Assumptions: none
Blockers: none
Next: build-fixer

---

# Run 2 — implementer ui (mode=fix, review batch R1 delta)

✅ LAYER COMPLETE — S02-search-location / ui (mode=fix, Run 2)
Files changed: `BlazorMAS/Components/Weather/LocationSearch.razor`
Migration needed: no
Build check: ✅ 0 errors after 1 build (`dotnet build BlazorMAS/BlazorMAS.csproj`)

## Issues
- R1-12: fixed — redundantes `if (ct.IsCancellationRequested) { return; }` in `RunDebouncedSearchAsync` entfernt; `Task.Delay(DebounceMs, ct)` wirft bei Abbruch `OperationCanceledException` (Fangblock vorhanden), Stale-Check via `ReferenceEquals(cts, _debounceCts)` nach `SearchAsync` unverändert. Komplexität ≈ 5.
- R1-13: fixed — `OnKeyDownAsync` ohne when-Guards: ArrowDown/ArrowUp nur noch `MoveActiveIndex(1)` / `MoveActiveIndex(-1)`; Guard `if (_candidates.Count == 0) { return; }` an den Anfang von `MoveActiveIndex` verschoben (Wrap-around unverändert). Enter → `await SelectActiveAsync(); break;`; neue Methode `SelectActiveAsync()` mit der Index-Grenzprüfung (`_activeIndex < 0 || >= Count → return`). Escape unverändert (Liste schließen, bricht nicht die laufende Suche — R1-05 deferred). Komplexität ≈ 5.
- R1-14: geprüft, nicht entfernt — `var ct = cts.Token;` in `OnInputAsync` war nach R1-01 tatsächlich ungenutzt (das Token wird erst in `RunDebouncedSearchAsync` aus `cts` geholt) und wurde daher entfernt. In `RunDebouncedSearchAsync` bleibt `var ct = cts.Token;` unverändert, da es dort `Task.Delay`/`SearchAsync` versorgt.

Unverändert: Debounce 300 ms, Cancel/Dispose der vorherigen CTS, beide Stale-Checks via `ReferenceEquals`, EC-01a-Hinweis, `WeatherServiceException`-Hinweis, Wrap-around-Semantik. Verhalten identisch, keine neuen Features.

Assumptions: none
Blockers: none
Next: build-fixer
