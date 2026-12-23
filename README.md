# M450 Gruppenarbeit – Testauftrag Bibliothek Musterstadt

**Gruppe:** _Name der Gruppe_
**Mitglieder:** _Vorname Name, Vorname Name, Vorname Name_
**Gewähltes Unit-Testing-Framework:** _MSTest oder xUnit_ (das nicht verwendete Projekt dürfen Sie löschen)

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
| | | | |
