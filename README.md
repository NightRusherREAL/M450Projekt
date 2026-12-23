# M450 Gruppenarbeit – Testauftrag Bibliothek Musterstadt

**Gruppe:** _Name der Gruppe_
**Mitglieder:** Nevio, _Vorname Name_, _Vorname Name_
**Gewähltes Unit-Testing-Framework:** xUnit (gleiches Framework wie in den Acceptance- und End-to-End-Tests)

---

## Applikation starten und Tests ausführen

| Was | Befehl (im Ordner der Solution) |
|---|---|
| Webapplikation starten | `dotnet run --project GIBZ.TestProject.Library.Web --launch-profile http` → http://localhost:5080 |
| Alle Tests ausführen | `dotnet test` |
| End-to-End-Tests | Zuerst die Webapplikation starten (siehe oben), dann `dotnet test GIBZ.TestProject.Library.EndToEndTests` |
| Tools installieren (einmalig) | `dotnet tool restore` |
| Code Coverage messen | `dotnet test --collect:"XPlat Code Coverage"` und danach `dotnet reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:coveragereport` |
| Mutation Testing (Stryker) | Im Ordner des Unit-Test-Projekts: `dotnet stryker` |

---

## Nachweise

Tragen Sie zu jedem Kriterium ein, **wo** die Lehrperson den Nachweis findet (Datei, Testklasse/-methode, Commit, Screenshot). Nicht auffindbare Nachweise werden nicht bewertet.

| Nr. | Kriterium | Wo zu finden | Bemerkung |
|---|---|---|---|
| 1 | Testkonzept | | |
| 2 | Traceability Matrix | | |
| 3 | Unit Tests (AAA, Benennung, parametrisiert) | | |
| 4 | Testdatenarten (normal, extrem, Grenzwert, abnormal) | | |
| 5 | Mocks mit Moq (Setup und Verify) | | |
| 6 | TDD für Anforderung A11 (Commits Rot → Grün → Refactor) | | |
| 7 | Acceptance Tests mit Reqnroll | | |
| 8 | End-to-End Tests mit Selenium | | |
| 9 | Testprotokoll und Fehlerliste | | |
| 10 | Qualitätsbericht (Coverage, Stryker, Cyclomatic Complexity) | | |

---

## Gefundene Fehler (Kurzfassung)

| Fehler-ID | Anforderung | Kurzbeschreibung | Gefunden durch Testfall |
|---|---|---|---|
| F-01 | A04 | DVD-Ausleihdauer beträgt 14 statt 7 Tage | TF-019 |
| F-02 | A01 | Suche nach Titel beachtet Gross-/Kleinschreibung | TF-010, TF-040, TF-047 |
| F-03 | A03 | Ausleihlimit erlaubt ein Medium zu viel (6 statt 5 bzw. 4 statt 3) | TF-017, TF-043 |
| F-04 | A05 | Verlängerung rechnet ab heute statt ab der bisherigen Rückgabefrist | TF-020, TF-045 |
| F-05 | A06 | Rückgabe am Tag der Frist kostet bereits Gebühr (immer 1 Tag zu viel) | TF-001, TF-003, TF-004, TF-046 |
| F-06 | A07 | Sperre greift erst über CHF 10.00 statt ab CHF 10.00 | TF-026, TF-028, TF-044 |
| F-07 | A09 | Unbekannte Mediennummer bei der Ausleihe zeigt Fehlerseite statt Meldung | TF-049 |

Details mit Reproduktionsschritten: `Dokumentation/Traceability Matrix und Testprotokoll.xlsx`, Blatt «Fehlerliste».
