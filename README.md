# M450 Gruppenarbeit – Testauftrag Bibliothek Musterstadt

**Gruppe:** NCN Bibliothek
**Mitglieder:** Nevio, Cyril, Nelio
**Gewähltes Unit-Testing-Framework:** xUnit (gleiches Framework wie in den Acceptance- und End-to-End-Tests)
**Branch mit der Abgabe:** `testauftrag`

---

## Voraussetzungen

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (siehe `global.json`, Version 10.0.100 oder neuer)
- Google Chrome (für die End-to-End-Tests; Selenium Manager lädt den passenden ChromeDriver automatisch)
- Git

## Applikation starten und Tests ausführen

Alle Befehle im Ordner der Solution (dort, wo `GIBZ.TestProject.Library.sln` liegt):

| Was | Befehl |
|---|---|
| Pakete und Tools wiederherstellen (einmalig) | `dotnet restore` und `dotnet tool restore` |
| Solution bauen | `dotnet build` |
| Webapplikation starten | `dotnet run --project GIBZ.TestProject.Library.Web --launch-profile http` → http://localhost:5080 |
| Unit Tests und Acceptance Tests | `dotnet test GIBZ.TestProject.Library.UnitTests.XUnit` und `dotnet test GIBZ.TestProject.Library.AcceptanceTests` |
| End-to-End-Tests | **Zuerst die Webapplikation in einem zweiten Terminal starten** (siehe oben), dann `dotnet test GIBZ.TestProject.Library.EndToEndTests` |
| Alle Tests | Webapplikation starten, dann `dotnet test` (ohne laufende Webapplikation schlagen die End-to-End-Tests fehl) |
| End-to-End-Tests mit firmenverwaltetem Chrome | Öffnet Chrome beim Start die Profilauswahl, bleibt der Test hängen. Dann in PowerShell: `$env:E2E_CHROME_VERSION="beta"; dotnet test GIBZ.TestProject.Library.EndToEndTests` (Selenium lädt «Chrome for Testing») |

Die Testdaten der Webapplikation (`Core/Data/SeedData.cs`) werden beim Start relativ zum heutigen Datum erstellt und nur im Arbeitsspeicher gehalten. Die End-to-End-Tests erwarten darum eine Webapplikation, die **am gleichen Tag gestartet** wurde.

## Qualität messen

| Was | Befehl |
|---|---|
| Code Coverage (alle Tests, Webapplikation muss laufen) | `dotnet test --collect:"XPlat Code Coverage"`, danach `dotnet reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:coveragereport` |
| Code Coverage nur Unit Tests | `dotnet test GIBZ.TestProject.Library.UnitTests.XUnit --collect:"XPlat Code Coverage" --results-directory TestResults/unit`, danach `dotnet reportgenerator -reports:"TestResults/unit/**/coverage.cobertura.xml" -targetdir:coveragereport/unit` |
| Code Coverage Unit + Acceptance Tests | wie oben zusätzlich `dotnet test GIBZ.TestProject.Library.AcceptanceTests --collect:"XPlat Code Coverage" --results-directory TestResults/acceptance`, danach `dotnet reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:coveragereport/all` |
| Mutation Testing (Stryker) | Im Ordner `GIBZ.TestProject.Library.UnitTests.XUnit`: `dotnet stryker` (Einstellungen in `stryker-config.json`, Bericht im Ordner `StrykerOutput`) |
| Cyclomatic Complexity | Visual Studio: «Analysieren → Codemetriken berechnen». Alternativ Roslyn-Regel CA1502: Datei `CodeMetricsConfig.txt` mit Inhalt `CA1502: 1` als `AdditionalFiles` ins Core-Projekt aufnehmen, in `.editorconfig` `dotnet_diagnostic.CA1502.severity = warning` setzen und bauen. Die Warnungen zeigen die Komplexität jeder Methode. |

Vor einer neuen Coverage-Messung den Ordner `TestResults` löschen, sonst fasst ReportGenerator auch alte Messungen zusammen. `TestResults`, `coveragereport` und `StrykerOutput` sind in `.gitignore` und werden nicht committet.

---

## Nachweise

| Nr. | Kriterium | Wo zu finden | Bemerkung |
|---|---|---|---|
| 1 | Testkonzept | [`Dokumentation/Testkonzept.docx`](Dokumentation/Testkonzept.docx) (Version 1.1) | Alle 14 Kapitel ausgefüllt. Risiken vor/nach Massnahmen: Kap. 5 (5 Risiken); Testarten mit Begründung, Testing-Matrix, Testquadranten und Testing-Pyramide: Kap. 6; Testabbruch- und Testendkriterien: Kap. 11; Personal: Kap. 13; Angaben pro Testart inkl. Regression und Nachtest: Kap. 14 |
| 2 | Traceability Matrix | [`Dokumentation/Traceability Matrix und Testprotokoll.xlsx`](Dokumentation/Traceability%20Matrix%20und%20Testprotokoll.xlsx), Blatt «Traceability Matrix» | A01–A11 sind mit 65 eindeutigen Testfällen (TF-001 bis TF-065) in 68 Zeilen verknüpft. TF-041, TF-046 und TF-048 prüfen je zwei Anforderungen. Testart und Resultat sind eingetragen, die Auswertung zählt eindeutige Testfälle und Verknüpfungen getrennt |
| 3 | Unit Tests (AAA, Benennung, parametrisiert, eine Assertion) | [`GIBZ.TestProject.Library.UnitTests.XUnit`](GIBZ.TestProject.Library.UnitTests.XUnit): `FeeCalculatorTests`, `LibraryServiceTests`, `LoanTests`, `MembershipFeeCalculatorTests` | 48 Testmethoden mit 86 Fällen. Kommentare `// Arrange`, `// Act`, `// Assert`; Benennung `Methode_Situation_ErwartetesResultat`; parametrisiert mit `[Theory]` und `[InlineData]` (z.B. `CalculateFee_AdultReturnsLate_ReturnsDailyRateTimesDaysLate`); eine Assertion pro Test |
| 4 | Testdatenarten (normal, extrem, Grenzwert, abnormal) | Kommentare `// Testdaten: ...` in allen vier Unit-Test-Klassen | Grenzwert: `CalculateFee_ReturnedOnDueDate_ReturnsZero`, `GetAnnualFee_AgeSixteenToTwentyFive_ReturnsTwenty` (16, 25); extrem: `CalculateFee_ReturnedOnLargestPossibleDate_ReturnsMaximum`, `GetAnnualFee_AgeOutOfRange_...` (`int.MaxValue`); abnormal: `CalculateFee_ReturnDateBeforeLoanDate_ReturnsZero`, `GetLoanPeriodInDays_UnknownMediumType_...`; normal: `Extend_LoanNotOverdue_NewDueDateIsOldDueDatePlusLoanPeriod` |
| 5 | Mocks mit Moq (Setup und Verify) | [`LibraryServiceTests`](GIBZ.TestProject.Library.UnitTests.XUnit/LibraryServiceTests.cs) | Alle 5 Abhängigkeiten (`IMemberRepository`, `IMediumRepository`, `ILoanRepository`, `IFeeCalculator`, `IDateProvider`) sind Mocks. Setup mit Rückgabewert: Konstruktor, Hilfsmethoden `SetupMember`, `SetupMedium`, ... und `Return_FeeCalculated_AddsFeeToOpenFeesOfMember`. Verify positiv: `Borrow_AvailableMedium_AddsLoanToRepository`, `Return_LoanedMedium_CallsFeeCalculatorWithTodayAsReturnDate`; Verify negativ (`Times.Never`): `Borrow_MediumAlreadyLoaned_DoesNotAddLoan`, `Borrow_OpenFeesTenOrMore_DoesNotAddLoan`, `Return_MediumNotLoaned_DoesNotCallFeeCalculator` |
| 6 | TDD für Anforderung A11 (Commits Rot → Grün → Refactor) | [`Core/Services/MembershipFeeCalculator.cs`](GIBZ.TestProject.Library.Core/Services/MembershipFeeCalculator.cs), [`MembershipFeeCalculatorTests`](GIBZ.TestProject.Library.UnitTests.XUnit/MembershipFeeCalculatorTests.cs); Commits `0a790f4` bis `bed6455` | 5 Zyklen Rot → Grün und ein Refactor-Commit, siehe Abschnitt [TDD](#tdd-für-a11-jahresbeitrag). Anzeigen mit `git log --oneline --grep A11` |
| 7 | Acceptance Tests mit Reqnroll | [`GIBZ.TestProject.Library.AcceptanceTests/Features`](GIBZ.TestProject.Library.AcceptanceTests/Features), [`StepDefinitions/LibrarySteps.cs`](GIBZ.TestProject.Library.AcceptanceTests/StepDefinitions/LibrarySteps.cs) | 7 Szenarien zu A01–A08 mit 19 Fällen, davon 4 Szenariogrundrisse mit Beispiele-Tabelle (Gherkin auf Deutsch: «Szenariogrundriss» = Scenario Outline, «Beispiele» = Examples). Steps mit Parametern `{int}`, `{string}`, `{decimal}` werden mehrfach verwendet (z.B. `Mitglied {int} das Medium {int} ausleiht` in 4 Szenarien) |
| 8 | End-to-End Tests mit Selenium | [`GIBZ.TestProject.Library.EndToEndTests/LibraryWebTests.cs`](GIBZ.TestProject.Library.EndToEndTests/LibraryWebTests.cs) | 10 Testmethoden mit 15 Fällen: Suche (A01), Ausleihe und Rückgabe (A02, A08), Verfügbarkeit nach Rückgabe (A08), unbekannte Nummern auf allen Seiten (A09), Mitgliederkonto mit einer bzw. zwei Ausleihen (A10), Smoketest über alle Seiten. Relativer XPath (z.B. `//table[@id='resultTable']//tr[td[1]='106']/td[@class='status']`), explizites Warten mit `WebDriverWait` (kein `Thread.Sleep`), Aufräumen in `Dispose()` |
| 9 | Testprotokoll und Fehlerliste | Excel, Blätter «Testprotokoll» und «Fehlerliste»; Commit `4791bff` (Dokumentation), Commits `02804e4` bis `43670b6` (Fehlerbehebungen) | Testlauf 1 (Commit `a742800`: 34 von 50 bestanden) und Schlusstest (Commit `a5f4e8e`: 65 von 65 bestanden) in getrennten Spalten, Zusammenfassung pro Testlauf. 7 Fehler mit Reproduktionsschritten, zuerst dokumentiert, danach je in einem eigenen Commit behoben |
| 10 | Qualitätsbericht (Coverage, Stryker, Cyclomatic Complexity) | [`Dokumentation/Qualitaetsbericht.pdf`](Dokumentation/Qualitaetsbericht.pdf) (1 Seite A4), Kurzfassung [unten](#qualitätsbericht-kurzfassung) | Refactoring in Commit `8e9438e`, zusätzliche Tests nach dem Mutation Testing in `09d42ce` und `a14284e` |

### Anzahl Tests (Schlusstest, Commit `a5f4e8e`)

| Stufe | Testmethoden / Szenarien | Ausgeführte Fälle | Resultat |
|---|---|---|---|
| Unit Tests (xUnit, Moq) | 48 Methoden | 86 | 86 bestanden |
| Acceptance Tests (Reqnroll) | 7 Szenarien | 19 | 19 bestanden |
| End-to-End-Tests (Selenium) | 10 Methoden | 15 | 15 bestanden |
| **Total** | | **120** | **120 bestanden, 0 übersprungen** |

Im Testprotokoll sind das 65 Testfälle mit eigener ID (TF-001 bis TF-065). Ein Testfall kann mehrere Fälle haben (z.B. jede `[InlineData]`-Zeile).

---

## TDD für A11 (Jahresbeitrag)

`MembershipFeeCalculator.GetAnnualFee(int age)` wurde in 5 Zyklen testgetrieben entwickelt. In jedem Zyklus kam zuerst ein Test, der fehlschlug (rot), danach nur so viel Code, dass er grün wurde. Am Schluss folgte ein Refactoring ohne neue Funktion.

| Zyklus | Rot (Test zuerst) | Grün (Code) | Regel |
|---|---|---|---|
| 1 | `0a790f4` | `69e192c` | 0–15 Jahre gratis |
| 2 | `3e48a33` | `05cd3fc` | 16–25 Jahre CHF 20.00 |
| 3 | `df03d1d` | `0f729ba` | 26–64 Jahre CHF 50.00 |
| 4 | `6905445` | `fd25b22` | ab 65 Jahren CHF 30.00 |
| 5 | `8568440` | `fd03352` | Alter unter 0 oder über 120 → `ArgumentOutOfRangeException` |
| Refactor | | `bed6455` | Konstanten statt Zahlen im Code, alle Tests bleiben grün |

Geprüfte Grenzwerte: 0, 15, 16, 25, 26, 64, 65, 120 sowie -1, 121, `int.MinValue` und `int.MaxValue` (TF-035 bis TF-039).

---

## Gefundene Fehler (Kurzfassung)

| Fehler-ID | Anforderung | Kurzbeschreibung | Gefunden durch Testfall | Behoben in |
|---|---|---|---|---|
| F-01 | A04 | DVD-Ausleihdauer beträgt 14 statt 7 Tage | TF-019 | `02804e4` |
| F-02 | A01 | Suche nach Titel beachtet Gross-/Kleinschreibung | TF-010, TF-040, TF-047 | `03e678c` |
| F-03 | A03 | Ausleihlimit erlaubt ein Medium zu viel (6 statt 5 bzw. 4 statt 3) | TF-017, TF-043 | `337d646` |
| F-04 | A05 | Verlängerung rechnet ab heute statt ab der bisherigen Rückgabefrist | TF-020, TF-045 | `62e9da2` |
| F-05 | A06 | Rückgabe am Tag der Frist kostet bereits Gebühr (immer 1 Tag zu viel) | TF-001, TF-003, TF-004, TF-046 | `9ceb6a0` |
| F-06 | A07 | Sperre greift erst über CHF 10.00 statt ab CHF 10.00 | TF-026, TF-028, TF-044 | `dfa48f4` |
| F-07 | A09 | Unbekannte Mediennummer bei der Ausleihe zeigt Fehlerseite statt Meldung | TF-049 | `43670b6` |

Details mit Reproduktionsschritten: Excel, Blatt «Fehlerliste». Alle Fehler sind behoben und nachgetestet (Nachtest Commit `8325b3c`). Im Schlusstest wurden keine neuen Fehler gefunden.

---

## Qualitätsbericht (Kurzfassung)

Der vollständige Bericht (eine Seite A4) ist [`Dokumentation/Qualitaetsbericht.pdf`](Dokumentation/Qualitaetsbericht.pdf). Gemessen am 02.01.2027 auf Commit `a5f4e8e`:

| Messgrösse | Wert | Vergleich Commit `44e9c5b` |
|---|---|---|
| Line Coverage Core (nur Unit Tests / Unit + Acceptance) | 60.8 % / 86.0 % | 57.7 % / 83.3 % |
| Branch Coverage Core (nur Unit Tests / Unit + Acceptance) | 88.4 % / 98.0 % | 86.5 % / 96.1 % |
| Branch Coverage Fachlogik (Services, Models), nur Unit Tests | 100 % (46 von 46) | 97.8 % (45 von 46) |
| Mutation Score (Stryker, Services und Models) | 81.82 % (72 getötet, 15 überlebt, 1 ohne Coverage) | 78.41 % (69 / 15 / 4) |
| Cyclomatic Complexity `FeeCalculator.CalculateFee` | 2 (nach Refactoring `8e9438e`), `GetDailyFee` 3 | 6 vor dem Refactoring (`8325b3c`) |

Der Vergleichswert 57.7 % ist 149 von 258 Zeilen (57.75 %). ReportGenerator zeigt 57.7 %, in einer früheren Version dieses README stand gerundet 57.8 %. Die zwei erklärten überlebenden Mutanten sind `daysLate <= 0` → `daysLate < 0` (äquivalenter Mutant) und die leere Fehlermeldung in `LibraryService.Borrow`. Clean-Code-Prinzip beim Refactoring: DRY.
