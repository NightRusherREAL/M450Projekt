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
| End-to-End-Tests mit firmenverwaltetem Chrome | Öffnet Chrome beim Start die Profilauswahl, bleibt der Test hängen. Dann in PowerShell: `$env:E2E_CHROME_VERSION="beta"; dotnet test GIBZ.TestProject.Library.EndToEndTests` (Selenium lädt «Chrome for Testing») |
| Tools installieren (einmalig) | `dotnet tool restore` |
| Code Coverage messen | `dotnet test --collect:"XPlat Code Coverage"` und danach `dotnet reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:coveragereport` |
| Mutation Testing (Stryker) | Im Ordner des Unit-Test-Projekts: `dotnet stryker` (Einstellungen in `stryker-config.json`) |

---

## Nachweise

| Nr. | Kriterium | Wo zu finden | Bemerkung |
|---|---|---|---|
| 1 | Testkonzept | `Dokumentation/Testkonzept.docx` | Risiken vor/nach Massnahmen: Kap. 5; Testarten, Testing-Matrix und Testing-Pyramide: Kap. 6; Testabbruch- und Testendkriterien: Kap. 11 |
| 2 | Traceability Matrix | `Dokumentation/Traceability Matrix und Testprotokoll.xlsx`, Blatt «Traceability Matrix» | A01–A11 mit 51 Testfällen (TF-001 bis TF-051) verknüpft, Testart und Resultat eingetragen |
| 3 | Unit Tests (AAA, Benennung, parametrisiert) | `GIBZ.TestProject.Library.UnitTests.XUnit`: `FeeCalculatorTests`, `LibraryServiceTests`, `MembershipFeeCalculatorTests` | 40 Testmethoden mit 78 Fällen. Kommentare `// Arrange`, `// Act`, `// Assert`; Benennung `Methode_Situation_ErwartetesResultat`; parametrisiert mit `[Theory]` und `[InlineData]`; eine Assertion pro Test |
| 4 | Testdatenarten (normal, extrem, Grenzwert, abnormal) | Kommentare `// Testdaten: ...` in allen drei Unit-Test-Klassen | Beispiele: Grenzwert `CalculateFee_ReturnedOnDueDate_ReturnsZero`, extrem `CalculateFee_ReturnedOnLargestPossibleDate_ReturnsMaximum`, abnormal `CalculateFee_ReturnDateBeforeLoanDate_ReturnsZero`, normal `Extend_LoanNotOverdue_...` |
| 5 | Mocks mit Moq (Setup und Verify) | `LibraryServiceTests` | Alle 5 Abhängigkeiten sind Mocks. Setup mit Rückgabewert: Konstruktor und Hilfsmethoden `SetupMember`, `SetupMedium`, ...; Verify: `Borrow_AvailableMedium_AddsLoanToRepository`, `Borrow_MediumAlreadyLoaned_DoesNotAddLoan`, `Return_LoanedMedium_CallsFeeCalculatorWithTodayAsReturnDate` |
| 6 | TDD für Anforderung A11 (Commits Rot → Grün → Refactor) | `Core/Services/MembershipFeeCalculator.cs`, `MembershipFeeCalculatorTests`; Commits `0a790f4` bis `bed6455` | 5 Zyklen Rot → Grün und ein Refactor-Commit. Anzeigen mit `git log --oneline --grep A11` |
| 7 | Acceptance Tests mit Reqnroll | `GIBZ.TestProject.Library.AcceptanceTests/Features/*.feature`, `StepDefinitions/LibrarySteps.cs` | 7 Szenarien zu A01–A08, davon 4 Szenariogrundrisse mit Beispiele-Tabelle (Gherkin auf Deutsch: «Beispiele» = Examples). Steps mit Parametern `{int}`, `{string}`, `{decimal}` werden mehrfach verwendet |
| 8 | End-to-End Tests mit Selenium | `GIBZ.TestProject.Library.EndToEndTests/LibraryWebTests.cs` | 4 Benutzerabläufe; Elemente per relativem XPath (z.B. `//table[@id='resultTable']//td[@class='title']`); explizites Warten mit `WebDriverWait` |
| 9 | Testprotokoll und Fehlerliste | Excel, Blätter «Testprotokoll» und «Fehlerliste»; Commit `4791bff` (Dokumentation), Commits `02804e4` bis `43670b6` (Fehlerbehebungen) | 7 Fehler mit Reproduktionsschritten. Erst dokumentiert, danach je in einem eigenen Commit behoben |
| 10 | Qualitätsbericht (Coverage, Stryker, Cyclomatic Complexity) | Abschnitt «Qualitätsbericht» weiter unten | Refactoring in Commit `8e9438e` |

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

Details mit Reproduktionsschritten: `Dokumentation/Traceability Matrix und Testprotokoll.xlsx`, Blatt «Fehlerliste». Alle Fehler sind behoben und nachgetestet.

---

## Qualitätsbericht

### Code Coverage

Gemessen mit Coverlet und ReportGenerator (Projekt Core, Stand Commit `44e9c5b`):

| Messgrösse | nur Unit Tests | Unit Tests + Acceptance Tests |
|---|---|---|
| Line Coverage | 57.8 % | 83.3 % |
| Branch Coverage | 86.5 % | 96.1 % (50 von 52) |

**Interpretation:** Die Fachlogik ist gut abgedeckt: LibraryService hat 90 % Line Coverage. Nur 2 Verzweigungen sind nicht getestet: der `_ => throw`-Zweig in `GetLoanPeriodInDays` (mit gültigen Medienarten nie erreichbar) und ein Zweig in `InMemoryLoanRepository.Add`. Die restlichen nicht abgedeckten Zeilen sind erklärbar:
- In FeeCalculator (84.2 %) und MembershipFeeCalculator (78.9 %) sind nur die `const decimal`-Konstanten «nicht abgedeckt». C# speichert decimal-Konstanten intern als statisches Feld und setzt den Wert direkt ein. Coverlet zählt diese Zeilen, obwohl sie nie ausgeführt werden. Die Logik selbst ist vollständig abgedeckt.
- `SystemDateProvider` (0 %), Teile von `SeedData` und die Methoden `FindMember`, `FindMedium` und `GetActiveLoans` braucht nur die Webapplikation. In den Tests ersetzen wir das Datum absichtlich durch einen Mock bzw. Stub. Diese Teile prüfen die End-to-End-Tests, die Coverlet aber nicht misst, weil die Webapplikation in einem eigenen Prozess läuft.

Eine hohe Coverage zeigt nur, dass Code *ausgeführt* wurde, nicht dass die Tests Fehler *finden*. Darum messen wir zusätzlich den Mutation Score.

### Mutation Testing (Stryker)

`stryker-config.json` mutiert nur die Fachlogik (`Services`, `Models`), denn `SeedData` enthält nur Testdaten und die Repositories sind in den Unit Tests Mocks. Ohne diese Einschränkung war der Score 41.88 %.

Der erste Lauf zeigte zwei echte Testlücken: `OrderBy` → `OrderByDescending` bei der Suche überlebte (es gab nur Suchen mit einem Treffer), und `Age < 16` → `Age <= 16` überlebte (kein Test mit einer 16-jährigen Person unter dem Limit). Wir haben dafür einen Test und eine Testdatenzeile ergänzt (Commit `09d42ce`). Danach wurden beide Mutanten getötet.

**Mutation Score: 78.41 %** (69 getötet, 15 überlebt, 4 ohne Coverage). FeeCalculator 91.67 %, MembershipFeeCalculator 95 %, LibraryService 74 %.

Zwei überlebende Mutanten erklärt:
1. **`if (daysLate <= 0)` → `if (daysLate < 0)` in `FeeCalculator.CalculateFee`:** Das ist ein *äquivalenter Mutant*. Bei `daysLate = 0` rechnet der mutierte Code weiter, aber 0 × Tagesansatz ergibt auch CHF 0.00. Das Resultat ist immer gleich, darum kann kein Test diesen Mutanten töten.
2. **Text der Exception, z.B. `$"Ausleihlimit von {maxLoans} Medien erreicht."` → `$""` in `LibraryService.Borrow`:** Die Unit Tests prüfen mit `Assert.Throws<LibraryException>` nur den *Typ* der Exception, nicht den Text. Ein leerer Text fällt deshalb nicht auf. Wir prüfen die Texte bewusst nicht in jedem Unit Test, weil sie sich oft ändern. Die wichtigste Meldung (A09, unbekannte Mediennummer) prüft der End-to-End-Test.

### Cyclomatic Complexity von `FeeCalculator.CalculateFee`

Gemessen mit den Roslyn Code Metrics (Regel CA1502, gleiche Berechnung wie Visual Studio «Analysieren → Codemetriken berechnen»):

| Methode | vor dem Refactoring | nach dem Refactoring |
|---|---|---|
| `CalculateFee` | 6 | 2 |
| `GetDailyFee` (neu) | – | 3 |

**Vorher:** 5 verschachtelte `if`-Anweisungen (5 + 1 = 6). Die gleiche Rechnung `daysLate * Ansatz` stand vier Mal im Code, die Halbierung für Kinder zwei Mal.
**Refactoring (Commit `8e9438e`):** Guard Clause am Anfang (`if (daysLate <= 0) return 0`), Tagesansatz in die eigene Methode `GetDailyFee` ausgelagert, Kinderrabatt nur noch an einer Stelle, Konstanten statt Zahlen und `Math.Min` für das Maximum von CHF 20.00.
**Clean-Code-Prinzip: DRY (Don't Repeat Yourself).** Jede Regel (Ansatz pro Medienart, Kinderrabatt, Maximum) steht nur noch an einer Stelle. Ändert die Bibliothek eine Regel, muss man nur eine Zeile anpassen.
Das Refactoring erfolgte erst, nachdem `CalculateFee` durch Unit Tests abgesichert und Fehler F-05 separat behoben war. Direkt nach dem Refactoring waren alle Tests grün (Unit Tests 76/76, Acceptance Tests 19/19). Auch der Schlussstand ist grün: Unit Tests 78/78, Acceptance Tests 19/19, End-to-End-Tests 4/4.
