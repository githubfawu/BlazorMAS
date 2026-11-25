---
title: "Validation 001 — Wetter-Prognose auf der Weather-Seite"
type: validation
plan_id: "20261125-weather-forecast"
feature_docs: "../features/20261125-weather-forecast/README.md"
date: 2026-11-25
validator: validator-blazor (AI-generated)
overall_score: 6
---

# Validation 001 — Wetter-Prognose auf der Weather-Seite

## Scorecard

| Agent | Score | Headline |
|-------|-------|----------|
| implementer-blazor | 1/10 | Endstand sauber, aber zwei vom Implementer verursachte Gate-3-Fix-Zyklen (R1, R2) plus Nacharbeit nach dem Build |
| build-fixer | 10/10 | Nur einmal eingesetzt (S06): ein minimaler Nullable-Fix an der Ursache, ohne `!` oder `#pragma` |
| unit-tester-blazor | 5/10 | Starke Asserts und echte Edge Cases, aber S04-Tests haben die falsche UV-Stufenzuordnung festgeschrieben und der UC-03-Happy-Path fehlte zunächst |
| documenter-blazor | 9/10 | Alle Artefakte vollständig und am richtigen Ort; die Icon-Pin-Historie ist dem falschen Gate zugeordnet |
| **Overall** | **6/10** | |

> Die Bewertung des Implementers folgt der Regel „jeder vom Implementer verursachte Gate-3-Fix-Zyklus = 🔴“. Sie bewertet also vor allem die Nacharbeitskosten. Die Qualität des Endstands ist deutlich besser, als der Score vermuten lässt (siehe Rationale).

## Accepted decisions (not scored)

| ID | Source | Decision | Affected agents | Deviation it explains |
|----|--------|----------|-----------------|------------------------|
| D1 | [requirements.md](../features/20261125-weather-forecast/requirements.md) (Vorgaben, Out of Scope), [decisions.md:84](../features/20261125-weather-forecast/decisions.md) | Keine Layer-Projekte; Schichten sind Ordner im UI-Projekt | implementer, unit-tester, documenter | Kein `AddApplication()`/`AddInfrastructure()`, kein `DomainException`-Basistyp, konkrete Services statt Interfaces (`LocationSearchService`, `WeatherCache`), ein einziges Testprojekt |
| D2 | requirements.md „Technical Constraints → Tests“ + Out of Scope | Keine bUnit-Tests, keine `HttpMessageHandler`- oder HTTP-Integrationstests | unit-tester, orchestrator | S05 ohne Tests; `GeocodingService`/`OpenMeteoWeatherApi` ungetestet (R1-04/R2-08 abgelehnt) |
| D3 | [decisions.md:39](../features/20261125-weather-forecast/decisions.md) (B1, human) | Material Design Icons statt `open-meteo/icons` | implementer, documenter | Abweichung von S01 Decision 3 und S05 Decision 5 |
| D4 | [decisions.md:28](../features/20261125-weather-forecast/decisions.md) (Security-Gate „Beide fixen“) | S-01 Self-Hosting unter `/img/weather/`; S-02 `RateLimitedHandler` 500/min | implementer, unit-tester | Neue Datei [RateLimitedHandler.cs](../../BlazorMAS/Services/RateLimitedHandler.cs) und Tests außerhalb des Plans |
| D5 | [phase5-security-S02-ratelimit.md](../_work/reports/phase5-security-S02-ratelimit.md) „Abweichung“ | Handler `transient` statt des beauftragten `AddSingleton`; Limiter bleibt statisch | implementer | Abweichung vom Auftrag, empirisch belegt (`InvalidOperationException` bei Wiederverwendung) |
| D6 | [R2-review.md](../_work/reports/R2-review.md) R2-10 → [phase5-infrastructure-fixes.md:39](../_work/reports/phase5-infrastructure-fixes.md) | `current=temperature_2m` statt `temperature_2m,weather_code,wind_speed_10m` (YAGNI) | implementer | Abweichung vom S03-`## Critical code` in [OpenMeteoWeatherApi.cs](../../BlazorMAS/Services/OpenMeteoWeatherApi.cs) |
| D7 | R2-05 (Gate „fix“) | Testname `..._ReturnsModerateAdvice` statt `..._ReturnsMediumAdvice` | unit-tester | Abweichung vom Testnamen in requirements.md UC-04 |
| D8 | S04 Skeleton + R2-delta | `SunProtectionLevel.None` bleibt als reserviertes Member | implementer | Enum-Member, das `Derive` nie vergibt |
| D9 | S06 Decision 3/4 + R3-11 | Fehler werden nicht gecacht; Key `(nameof(WeatherCache), location)`; TTL-Ablauf ungetestet (kein `TimeProvider`) | implementer, unit-tester | Kein TTL-Test, kein `TimeProvider` |
| D10 | R3-Gate „ok“, security-review.md | 11 R3-Punkte deferred; Security-Lows S03–S10 bleiben offen | alle | Bekannte offene Punkte im README |

## Not attributed (cause skeleton / requirement / environment — not scored)

| Fix ID | Slice/Layer | Cause | Defect |
|--------|-------------|-------|--------|
| B1 / B1a | S01/domain | skeleton + requirement | S01 Decision 3 schrieb `https://cdn.jsdelivr.net/gh/open-meteo/icons@main/` vor. Das Repo existiert nicht (vom Implementer per 404 belegt: [S01-wx-model-implementer-domain.md](../_work/reports/S01-wx-model-implementer-domain.md)). Zwei Fix-Läufe für Basis-URL und `svg/`-Präfix |
| R1-09-Pin | Phase 5/domain | **umgeordnet: orchestrator (Task-Prompt)** statt implementer | Der Tag `v7.4.47` kam laut [phase5-domain-fixes.md:42](../_work/reports/phase5-domain-fixes.md) aus dem Auftrag („von der Aufgabe vorgeschlagener Tag“). Der Implementer hat ihn offen als ungeprüfte Annahme markiert. Die Korrektur auf die npm-URL folgte im selben Bericht (Z. 46–47). Laut Bericht geschah das in **Phase 5**, nicht in R1 |
| R2-10 | S03/application | skeleton | Das Critical code von S03 verlangte die ungenutzten `current`-Felder |
| R3-02 (Teil), R3-05, R3-06, R3-09 | S05/ui | skeleton | Das Critical code von S05 schrieb `CancellationToken.None`, `ex.Message` in der UI, einen hart codierten Fallback-Pfad und `alt=Description` vor |
| S-01 | S01/S05 | requirement | Die Anforderungen verlangten selbst das Laden über ein CDN (DSGVO-Risiko) |
| S-02 | S02/S03 | requirement | Ein Rate-Limit war in den Anforderungen nicht vorgesehen |
| unit-tester „no response“ ×2 | Phase 5/tests | environment | Agent-Ausfall; der dritte Versuch war erfolgreich |
| S01 „Build-Fehler 2×“ | S01/tests | **umgeordnet: unit-tester (selbst behoben)** | Laut [S01-wx-model-build-fixer.md:5-10](../_work/reports/S01-wx-model-build-fixer.md) hatte der Build-Fixer 1 Iteration und keine Fixes. Der CS0246-Fehler entstand in den eigenen Testdateien des Unit-Testers, der ihn selbst behoben hat ([S01-wx-model-unit-tester.md:32](../_work/reports/S01-wx-model-unit-tester.md)) |

**Umordnung gegenüber run_log:** Für S04/R2-05 nennt das run_log `cause=skeleton`. Die Ursache wird hier auf **implementer** umgeordnet. Der Implementer schrieb: „per the table there is no separate 'very high' band“ ([S04-sun-advice-implementer-domain.md:6](../_work/reports/S04-sun-advice-implementer-domain.md)). Die UC-04-Tabelle nennt aber ausdrücklich „8–10 sehr hoch“. Das ist eine falsch gelesene Tabellenzeile. Das unerklärte `None`-Member im Skeleton hat den Fehler begünstigt (siehe Planner-Bewertung).

## Efficiency

| Batch | Fix cycles (implementer / other) | Strong calls | Local calls | Slice file chars written by planner (skeleton + critical) |
|-------|----------------------------------|--------------|-------------|------------------------------------------------------------|
| R1 (S00–S02) | 1 / 1 (B1: skeleton) | ≈3 (Review + 2 Delta) [run_log missing] | ≈12 laut Berichtsdateien [run_log missing] | 3 212 |
| R2 (S03–S04) | 1 / 0 | 2 (Review + Delta) [run_log missing] | ≈12 [run_log missing] | 2 499 |
| R3 (S05–S06) | 0 / 0 (Gate „ok“) | 1 [run_log missing] | ≈7 [run_log missing] | 1 921 |
| Phase 5 + Security | — / 2 (S-01, S-02: requirement) | 1 (Security-Review full) [run_log missing] | ≈12 inkl. 2 Agent-Ausfälle | — |

## implementer-blazor — 1/10

### Strengths
- In S01 wurde die nicht existierende Icon-Quelle des Skeletons sofort mit Belegen (404, GitHub-API) als Blocker gemeldet, statt eine Lösung zu erfinden ([S01-wx-model-implementer-domain.md](../_work/reports/S01-wx-model-implementer-domain.md)).
- Die Abweichung bei der Registrierung des `RateLimitedHandler` wurde empirisch verifiziert und sauber dokumentiert ([phase5-security-S02-ratelimit.md](../_work/reports/phase5-security-S02-ratelimit.md)).
- D1 wird durchgehend eingehalten: Komponenten injizieren nur `LocationSearchService` und `WeatherCache` ([Weather.razor:4](../../BlazorMAS/Components/Pages/Weather.razor#L4), [LocationSearch.razor:3](../../BlazorMAS/Components/Weather/LocationSearch.razor#L3)).
- Die DDD-Begriffe stimmen 1:1 mit dem Glossar überein. Die Benutzereingabe wird nicht geloggt ([LocationSearch.razor:120](../../BlazorMAS/Components/Weather/LocationSearch.razor#L120)). Die URL wird mit `Uri.EscapeDataString` kodiert, und die Exception-Filter sind spezifisch ([GeocodingService.cs](../../BlazorMAS/Services/GeocodingService.cs)).
- Endstand: Build 0/0, Methoden ≤ 80 Zeilen, Stale-Response- und CTS-Handling in beiden Komponenten korrekt.

### Findings

| # | Severity | File:Line | Rule | Finding | Deduction |
|---|----------|-----------|------|---------|-----------|
| 1 | 🔴 critical | [LocationSearch.razor:70](../../BlazorMAS/Components/Weather/LocationSearch.razor#L70), [GeocodingService.cs](../../BlazorMAS/Services/GeocodingService.cs) / [R1-review.md](../_work/reports/R1-review.md) R1-01..03 | Rework: Gate-3-Fix-Zyklus | R1-Fix-Zyklus wegen Komplexität in selbst entworfenen Methoden. Der erste Fix war unvollständig (R1-12/R1-13, [R1-review-delta.md](../_work/reports/R1-review-delta.md)), deshalb waren ein zweiter Fix-Lauf und eine zweite Delta-Prüfung nötig | −3 |
| 2 | 🔴 critical | [WeatherForecastService.cs](../../BlazorMAS/Services/WeatherForecastService.cs), [SunProtectionAdvice.cs](../../BlazorMAS/Weather/SunProtectionAdvice.cs) / [R2-review.md](../_work/reports/R2-review.md) R2-01..03, R2-05 | Rework: Gate-3-Fix-Zyklus; Domain-Checkliste (Bänder) | R2-Fix-Zyklus mit 3 Fix-Läufen: Komplexität in S03 und eine um eine Stufe verschobene UV-Zuordnung in S04 (UC-04-Zeile „8–10 sehr hoch“ falsch gelesen) | −3 |
| 3 | 🟡 medium | [S06-change-location-build-fixer.md](../_work/reports/S06-change-location-build-fixer.md) → [WeatherCache.cs:50](../../BlazorMAS/Services/WeatherCache.cs#L50) | Rework: build-fixer-Reparatur | CS8600/CS8603 durch `out WeatherForecast cached` ohne Nullable; der Implementer hat die Warnung erkannt, aber weitergegeben | −1 |
| 4 | 🟡 medium | [WeatherForecastService.cs:49](../../BlazorMAS/Services/WeatherForecastService.cs#L49), [:84](../../BlazorMAS/Services/WeatherForecastService.cs#L84), [:123](../../BlazorMAS/Services/WeatherForecastService.cs#L123), [:141](../../BlazorMAS/Services/WeatherForecastService.cs#L141) | csharp-conventions: „no null-forgiving `!`“ | Fünf `!`-Operatoren, obwohl `ValidateDaily` die Werte bereits prüft. Ein nicht-nullbarer Rückgabetyp aus der Validierung würde sie überflüssig machen | −1 |
| 5 | 🟡 medium | [R3-review.md](../_work/reports/R3-review.md) R3-03, R3-04 | Domain-Checkliste: „Derived values … computed from the same (rounded) value that is displayed“ | Die UV-Anzeige nutzte `Math.Round`, die Ableitung `Math.Ceiling`; „Heute“ wurde aus `DateTime.Now` statt aus der Ortszeit berechnet. Beides war nicht vom Skeleton vorgegeben und wurde erst in Phase 5 behoben | −1 |
| 6 | ⚪ low | [Weather.razor:48-49](../../BlazorMAS/Components/Pages/Weather.razor#L48-L49), [ForecastDayCard.razor:4-6](../../BlazorMAS/Components/Weather/ForecastDayCard.razor#L4-L6), [WeatherCondition.cs:103](../../BlazorMAS/Weather/WeatherCondition.cs#L103) | Kommentare sollen stimmen | Kommentare sprechen nach dem Self-Hosting noch von „via jsDelivr“ bzw. „CDN-Symbol“ | 0 |
| 7 | ⚪ low | [WeatherForecast.cs:10](../../BlazorMAS/Weather/WeatherForecast.cs#L10), [WeatherForecastService.cs:11](../../BlazorMAS/Services/WeatherForecastService.cs#L11), [WeatherCondition.cs:108](../../BlazorMAS/Weather/WeatherCondition.cs#L108) | Genauigkeit der XML-Docs | Falsche Slice-Verweise („Cache-Key in S04“, „S04/S05“) wurden aus dem Slice übernommen; „EC-02b“ ist keine ID aus requirements.md | 0 |
| 8 | ⚪ low | [Weather.razor:113](../../BlazorMAS/Components/Pages/Weather.razor#L113) | UI-Checkliste: CTS „cancelled and disposed“ | `Dispose()` bricht `_loadCts` ab, gibt ihn aber nicht frei | 0 |

### Rationale
Abzüge: 10 − 3 − 3 − 1 − 1 − 1 = 1. Ausschlaggebend sind die zwei Fix-Zyklen R1 und R2, die starke Modellaufrufe gekostet haben (Review + Deltas). Die Komplexitätsgrenze > 5 steht nur in [reviewer-blazor.agent.md:85](../../.github/agents/reviewer-blazor.agent.md) und nicht in den Implementer-Layer-Checklisten (siehe Recommendations). Der Rework-Zyklus wird trotzdem dem Implementer zugerechnet, weil die Methoden in R1 und R2 von ihm selbst entworfen waren. R2-05 war unabhängig davon ein inhaltlicher Fehler. Codequalität, Architektur, Sicherheit und DDD-Benennung im Endstand liegen eher auf dem Niveau 7–8.

## build-fixer — 10/10

### Deployment statistics

| Slice | Iterations | Fixes | Error codes | Escalated |
|-------|------------|-------|-------------|-----------|
| S01 | 1 | 0 | — (run_log nennt 2 Fehler; der Bericht widerlegt das) | no |
| S02 (3 Läufe) | 1 / 1 / 1 | 0 | — | no |
| S03, S05, R2-Fix | 1 | 0 | — | no |
| S06 | 2 | 1 | CS8600, CS8603 | no |
| Phase 5 (2 Läufe) | 1 / 1 | 0 | — | no |

### Findings
- ⚪ [S01-wx-model-build-fixer.md:14-16](../_work/reports/S01-wx-model-build-fixer.md): Der Bericht erklärt den Icon-Blocker für „already resolved“ und nennt `BASE_URL` „consistent with the existing `svg/weather-*.svg` names“. Genau diese Kombination ergab das doppelte `svg/svg/` mit 404 (B1a). Die Aussage liegt außerhalb seines Auftrags und hat keinen Code verändert, ist aber falsch. Kein Abzug.

### Rationale
Der einzige echte Fix ([WeatherCache.cs:50](../../BlazorMAS/Services/WeatherCache.cs#L50): `out WeatherForecast? cached` + `&& cached is not null`) ist minimal, setzt an der Ursache an und kommt ohne `!` oder `#pragma` aus. Neue Projektreferenzen gibt es nicht. Alle Fehler gehen auf den Implementer zurück. Die Stichprobe ist klein (ein Einsatz). Insgesamt ein positives Signal für die Build-Disziplin des Implementers.

## unit-tester-blazor — 5/10

### UC/EC coverage matrix

| ID | Test | Happy / Edge | Status |
|----|------|--------------|--------|
| UC-01 | `Location_UC01_SearchLocation_WithValidName_ReturnsCandidateList` | Happy (+ Trim, MAX_RESULTS) | ✅ |
| EC-01a | `Location_EC01a_WhenQueryTooShort_GeocodingFakeIsNotCalled` (5 DataRows) | Edge | ✅ |
| UC-02 | `WeatherForecast_UC02_LoadWeatherForecast_WithValidLocation_ReturnsFiveDays` | Happy | ✅ |
| UC-02 MAPPING | `WeatherForecast_UC02_MapApiResponse_WithOpenMeteoPayload_ReturnsDailyWeatherValues` (+ fehlende UV-/Current-Werte) | Happy + Edge | ✅ |
| EC-02a | `WeatherForecast_EC02a_WhenApiFails_…`, `_WhenApiTimesOut_…`, `_WhenCallerCancels_…`, `_WhenDailyFieldsAreMissing_…` (8 Rows), `_WhenDailyArraysHaveDifferentLength_…`, `WeatherCache_EC02a_…`, `RateLimitedHandler_EC02a_…` | Edge | ✅ |
| UC-03 HAPPY | `WeatherCache_UC03_GetOrLoadAsync_WithDifferentLocation_LoadsNewForecast` | Happy | ✅ (erst in Phase 5, R3-01) |
| UC-03 CACHE HIT | `WeatherCache_UC03_GetOrLoadAsync_WithCachedLocation_ReturnsCachedForecastWithoutSecondApiCall` | Happy | ✅ |
| UC-04 | `SunProtectionAdvice_UC04_Derive_WithUvIndex5_ReturnsModerateAdvice` (D7) | Happy | ✅ |
| UC-04 BOUNDARY | `SunProtectionAdvice_UC04_Derive_WithUvIndexBoundary_ReturnsExpectedLevel` (11 Rows), Fractional, Null, NaN | Edge | ✅ |

Endstand: 90/90. Ein großer Teil der Tests prüft Fehler-, Grenz- und Null-Fälle sowie Cancellation. Fehler werden mit `ThrowsExactlyAsync` geprüft. Es gibt nur handgeschriebene Fakes, kein `.Result` und kein `[Ignore]`.

### Findings

| # | Severity | Evidence | Rule | Finding | Deduction |
|---|----------|----------|------|---------|-----------|
| 1 | 🟠 high | [S04-sun-advice-unit-tester.md](../_work/reports/S04-sun-advice-unit-tester.md) („keine funktionale Diskrepanz“), [R2-review.md](../_work/reports/R2-review.md) R2-05 „Doku/Test inkonsistent“ | Assertion strength / Behaviour vs. UC | Der Tester bemerkte die verschobenen Stufen, erklärte sie aber für korrekt. Die Boundary-Tests haben die falsche Zuordnung (3–5 → Low) festgeschrieben, statt den Fehler aufzudecken | −2 |
| 2 | 🟡 medium | [R3-review.md](../_work/reports/R3-review.md) R3-01 | Jede abgeleitete UC-Prüfung | Der UC-03-Happy-Path (`…ChangeLocation_LoadsNewLocationForecast` in requirements.md) fehlte bei der Lieferung von S06. Ein konstanter Cache-Key hätte alle Tests bestanden | −1 |
| 3 | 🟡 medium | [R2-review.md](../_work/reports/R2-review.md) R2-04 | Beyond the happy path | Der Durchreich-Zweig bei Abbruch durch den Aufrufer war ungetestet und brauchte Nacharbeit im R2-Fix-Zyklus | −1 |
| 4 | 🟡 medium | [WeatherConditionTests.cs:91](../../BlazorMAS.Tests/Weather/WeatherConditionTests.cs#L91), [WeatherCacheTests.cs](../../BlazorMAS.Tests/Services/WeatherCacheTests.cs) | testing-requirements: `{Aggregate}_{UCid}_…` | Die erfundene ID `EC02b` steht nicht in requirements.md. Die UC-03-Tests heißen `WeatherCache_…` statt `WeatherForecast_UC03_ChangeLocation_…` wie in requirements.md vorgegeben | −1 |
| 5 | ⚪ low | [RateLimitedHandlerTests.cs:32](../../BlazorMAS.Tests/Services/RateLimitedHandlerTests.cs#L32) | Stability | Wegen des statischen Limiters kann ein Test bis zu 65 s warten. Das ist bewusst entworfen und dokumentiert, macht den Lauf aber langsam | 0 |

### Rationale
Abzüge: 10 − 2 − 1 − 1 − 1 = 5. Positiv: In S03 fand der Tester die Timeout-Lücke in `FetchAsync` und behob sie in der richtigen Schicht ([S03-load-forecast-unit-tester.md](../_work/reports/S03-load-forecast-unit-tester.md)). Die Rate-Limiter-Tests hängen trotz globalem Zustand nicht von der Reihenfolge ab. Schwerer wiegt, dass in S04 eine klare Abweichung von der UC-04-Tabelle bemerkt und trotzdem „grün getestet“ wurde. Die zwei „no response“-Ausfälle haben Umgebungsursachen und werden nicht abgezogen.

## documenter-blazor — 9/10

### Completeness checklist

| Artefact | Expected location | Present | Notes |
|----------|-------------------|---------|-------|
| README.md | docs/features/20261125-weather-forecast/ | ✅ | 90/90 stimmt mit [phase5-security-tests.md](../_work/reports/phase5-security-tests.md) überein |
| architecture.md | dito | ✅ | Relative Links, Mermaid, D1 erklärt |
| decisions.md | dito | ✅ | Je ein Eintrag für R1, R2, R3, Security und Phase 5; Gate-Texte wörtlich |
| obstacles.md | dito | ✅ | Pflicht, weil `fix`-Zyklen stattfanden |
| runbook.md | dito | ✅ | Asset-Upgrade und Rate-Limit als echte Betriebsschritte; keine Secrets |
| requirements.md / plan.md | dito, `archived: true` | ✅ | |
| ADR | docs/adr/ | — | Vorgeschlagen, vom Menschen abgelehnt → korrekt nicht angelegt |
| Templates | docs/_templates/ | n/a | Ordner existiert im Repo nicht; Struktur nicht prüfbar, kein Abzug |

### Findings

| # | Severity | File:Line | Finding | Deduction |
|---|----------|-----------|---------|-----------|
| 1 | 🟡 medium | [decisions.md:74-80](../features/20261125-weather-forecast/decisions.md), [obstacles.md:25-29](../features/20261125-weather-forecast/obstacles.md) | Der Wechsel von `@latest` auf die gepinnte npm-URL wird als R1-Folgereparatur geführt. Laut [phase5-domain-fixes.md:17,46-47](../_work/reports/phase5-domain-fixes.md) geschah er in Phase 5. Der eigentliche Blocker (Tag `v7.4.47` existiert nicht, 404) fehlt in obstacles.md. Die R1-Folgereparaturen waren R1-12/R1-13. Das run_log enthält dieselbe Vermischung, die Berichte erlauben aber die korrekte Zuordnung | −1 |
| 2 | ⚪ low | [decisions.md:93](../features/20261125-weather-forecast/decisions.md) | „source: planner“ – der Namens-Präfix stammt aus R3-11 (Reviewer) | 0 |
| 3 | ⚪ low | [decisions.md:91](../features/20261125-weather-forecast/decisions.md) | „Related ADR: … noch nicht angelegt“ – nach der Ablehnung durch den Menschen veraltet | 0 |

### Rationale
Abzüge: 10 − 1 = 9. Ort, Vollständigkeit, Größenbudgets (README 79, architecture 110, decisions 107 Zeilen laut [full-documenter.md](../_work/reports/full-documenter.md)) und Vertraulichkeit sind einwandfrei. Die Testzahlen hat der Documenter selbst nachgeprüft. Der Endstand (Self-Hosting, Rate-Limit) wird gegenüber den überholten Slice-Texten korrekt nachgezeichnet.

## planner-blazor — assessment (no score)

Die Zerlegung S00–S06 in vier Waves ist sinnvoll. S00 hat korrekt erkannt, dass das Testprojekt ohne `.csproj` war. Alle Slices liegen im Zeichenbudget (max. 1 489 Skeleton-Zeichen bei S03), und die Review-Batches umfassen höchstens 3 Slices. D1 ist vorbildlich kodiert: Der Plan bildet jede Schicht explizit auf einen Ordner ab, und keinem Agenten unterlief ein Layer-Fehler. Die meiste Nacharbeit kam aus den Slice-Dateien selbst. S01 Decision 3 schrieb eine nicht existierende Icon-Quelle vor (B1, zwei Fix-Läufe). Das S04-Skeleton führte ein unerklärtes `None`-Member ein, das die R2-05-Fehlzuordnung begünstigt hat. Das Critical code von S05 schrieb `ex.Message` in der UI, `CancellationToken.None` und einen hart codierten Fallback-Pfad vor; daraus wurden die Befunde R3-02/05/06/09. Dazu kommen Inkonsistenzen: S03 nennt „review batch: R1“ statt R2 ([S03-load-forecast.md:2](../_work/slices/S03-load-forecast.md)), und S01/S03 verweisen für den Cache auf „S04“ statt S06. Diese Verweise sind in die XML-Docs gewandert. Die Slice-Dateien enthalten keine konkreten Testnamen, nur `tests: UC-xx`. Die Ursache ist das fehlende `Expand-SliceContext.ps1`; der Planner hat diese Lücke aber transparent gemeldet.

## orchestrator-blazor — assessment (no score)

D1 wurde in allen Phasen respektiert. Jedes menschliche Gate ist mit wörtlichem Text belegt („fix“, „fix“, „ok“, „Beide fixen“). Das Security-Gate wurde wegen zwei 🟠-Befunden korrekt geöffnet. Nach zwei „no response“-Ausfällen des Unit-Testers war der dritte Versuch angemessen und erfolgreich. Die Ablehnung von R1-04/R2-08 ist durch requirements.md gedeckt („Keine `HttpMessageHandler`-Tests“, Out of Scope). Als „Repo-Konvention“ begründet ist sie aber ungenau: [testing-requirements](../../.github/instructions/testing-requirements.instructions.md) verbietet solche Stubs nicht, und [RateLimitedHandlerTests.cs](../../BlazorMAS.Tests/Services/RateLimitedHandlerTests.cs) nutzt selbst einen handgeschriebenen `HttpMessageHandler`. Ein Gate-Text des Menschen zu dieser Ablehnung ist nicht festgehalten. Die eigene Prüfung der CDN-URL per curl war richtig. Laut [phase5-domain-fixes.md:42](../_work/reports/phase5-domain-fixes.md) stammt der ungültige Tag `v7.4.47` aber aus dem Task-Prompt des Orchestrators. Das run_log schreibt den Fehler dem Implementer zu und ordnet ihn R1 statt Phase 5 zu. Ebenso nennt das run_log für S01 zwei Build-Fehler, die der Build-Fixer gefixt habe; der Bericht zeigt 0 Fixes. Weitere Lücken im run_log: keine Zahlen zu starken/lokalen Aufrufen, keine Ursachen für R2-01..04. Außerdem bekam der Security-Reviewer falsche Slice-Dateinamen ([security-review.md:5](../_work/reports/security-review.md)).

## Recommendations

1. [.github/implementer-layers/](../../.github/implementer-layers/) (alle vier Checklisten): den Punkt „Cyclomatic complexity ≤ 5 pro Methode“ aus [reviewer-blazor.agent.md:85](../../.github/agents/reviewer-blazor.agent.md) aufnehmen. Beide Fix-Zyklen gingen auf diese nur dem Reviewer bekannte Regel zurück.
2. [unit-tester-blazor](../../.github/agents/) Agent-Datei: Regel ergänzen „Weicht die Implementierung von einer UC-Tabelle ab, Test gegen die Anforderung schreiben und als Blocker melden – nie die Implementierung grün testen“ (S04).
3. [planner-blazor.agent.md](../../.github/agents/planner-blazor.agent.md): Externe URLs und Asset-Quellen in Decisions/Skeleton müssen vor dem Schreiben verifiziert sein. Enum-Member ohne fachliche Entsprechung (z. B. `None`) müssen in den Decisions erklärt werden. Critical code darf kein `ex.Message` in der UI vorschreiben.
4. [orchestrator-blazor.agent.md](../../.github/agents/orchestrator-blazor.agent.md): Task-Prompts dürfen keine unverifizierten Versionen/Tags vorschlagen. Das run_log muss pro Batch `calls: strong/local` und je Fix-ID die `cause` enthalten; Ursachen erst nach Abgleich mit dem Agentenbericht eintragen.
5. `.github/scripts/Expand-SliceContext.ps1` anlegen, damit Testnamen aus requirements.md in den Slice-Kontext gelangen. Die Abweichungen bei den UC-03-Testnamen und die erfundene `EC-02b` wären so vermeidbar gewesen.
