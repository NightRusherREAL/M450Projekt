using GIBZ.TestProject.Library.Core.Data;
using GIBZ.TestProject.Library.Core.Models;
using GIBZ.TestProject.Library.Core.Services;
using Moq;

namespace GIBZ.TestProject.Library.UnitTests.XUnit;

/// <summary>
/// Unit Tests für den LibraryService.
/// Der LibraryService wird isoliert getestet: Alle Abhängigkeiten (Repositories, IFeeCalculator,
/// IDateProvider) werden mit Moq durch Mocks ersetzt. So testen wir nur die Logik im LibraryService.
/// Benennung der Tests: Methode_Situation_ErwartetesResultat
/// </summary>
public class LibraryServiceTests
{
    #region Felder und Konstruktor
    // Nummern, die in den meisten Tests verwendet werden.
    private const int MemberId = 1;
    private const int MediumId = 101;
    private const int UnknownId = 999;

    // Alter für ein erwachsenes Mitglied und für ein Kind (unter 16).
    private const int AdultAge = 30;
    private const int ChildAge = 10;

    // Fixes "heutiges" Datum, damit die Tests nicht vom echten Datum abhängen.
    private static readonly DateOnly Today = new DateOnly(2027, 1, 20);

    // Die Mocks ersetzen die echten Abhängigkeiten.
    private readonly Mock<IMemberRepository> memberRepositoryMock = new Mock<IMemberRepository>();
    private readonly Mock<IMediumRepository> mediumRepositoryMock = new Mock<IMediumRepository>();
    private readonly Mock<ILoanRepository> loanRepositoryMock = new Mock<ILoanRepository>();
    private readonly Mock<IFeeCalculator> feeCalculatorMock = new Mock<IFeeCalculator>();
    private readonly Mock<IDateProvider> dateProviderMock = new Mock<IDateProvider>();

    // Das Objekt, das wir testen.
    private readonly LibraryService libraryService;

    /// <summary>
    /// Wird vor jedem Test ausgeführt (xUnit erstellt pro Test eine neue Instanz).
    /// Richtet die Mocks mit Standardwerten ein und erstellt den LibraryService.
    /// </summary>
    public LibraryServiceTests()
    {
        // Setup: Der Datums-Mock liefert immer unser fixes Datum.
        this.dateProviderMock.Setup(d => d.Today).Returns(Today);

        // Setup: Standardmässig hat jedes Mitglied keine aktiven Ausleihen.
        this.loanRepositoryMock.Setup(r => r.GetActiveByMember(It.IsAny<int>())).Returns(new List<Loan>());

        // Dependency Injection: Wir geben dem LibraryService die Mocks statt der echten Objekte.
        this.libraryService = new LibraryService(
            this.memberRepositoryMock.Object,
            this.mediumRepositoryMock.Object,
            this.loanRepositoryMock.Object,
            this.feeCalculatorMock.Object,
            this.dateProviderMock.Object);
    }
    #endregion
    #region Mediensuche
    // ---------------------------------------------------------------
    // A01 Mediensuche
    // ---------------------------------------------------------------

    /// <summary>
    /// A01: Ein leerer Suchbegriff liefert alle Medien.
    /// </summary>
    [Theory]
    [InlineData("")]     // Testdaten: Grenzwert (leerer Text)
    [InlineData("   ")]  // Testdaten: abnormal (nur Leerzeichen)
    [InlineData(null)]   // Testdaten: abnormal (kein Suchbegriff)
    public void Search_EmptySearchTerm_ReturnsAllMedia(string? searchTerm)
    {
        // Arrange
        this.SetupSearchMedia();

        // Act
        var result = this.libraryService.Search(searchTerm);

        // Assert
        Assert.Equal(3, result.Count);
    }

    /// <summary>
    /// A01: Die Treffer sind alphabetisch nach Titel sortiert.
    /// </summary>
    [Fact]
    public void Search_EmptySearchTerm_ReturnsMediaSortedByTitle()
    {
        // Arrange
        // Testdaten: normal
        this.SetupSearchMedia();
        var expectedTitles = new List<string> { "Clean Code", "Heidi", "Momo" };

        // Act
        var result = this.libraryService.Search("");

        // Assert
        Assert.Equal(expectedTitles, result.Select(m => m.Title).ToList());
    }

    /// <summary>
    /// A01: Ein Teil des Titels genügt, Gross-/Kleinschreibung spielt keine Rolle.
    /// </summary>
    [Theory]
    [InlineData("Heidi")]  // Testdaten: normal (genauer Titel)
    [InlineData("heidi")]  // Testdaten: normal (alles klein geschrieben)
    [InlineData("HEID")]   // Testdaten: normal (Teilwort, alles gross geschrieben)
    [InlineData("eid")]    // Testdaten: normal (Teilwort aus der Mitte)
    public void Search_PartOfTitleInAnyCase_FindsMedium(string searchTerm)
    {
        // Arrange
        this.SetupSearchMedia();

        // Act
        var result = this.libraryService.Search(searchTerm);

        // Assert
        Assert.Equal(new List<string> { "Heidi" }, result.Select(m => m.Title).ToList());
    }

    /// <summary>
    /// A01: Man kann auch nach dem Autor suchen.
    /// </summary>
    [Fact]
    public void Search_PartOfAuthorInLowerCase_FindsMedium()
    {
        // Arrange
        // Testdaten: normal ("ende" ist ein Teil von "Michael Ende")
        this.SetupSearchMedia();

        // Act
        var result = this.libraryService.Search("ende");

        // Assert
        Assert.Equal(new List<string> { "Momo" }, result.Select(m => m.Title).ToList());
    }

    /// <summary>
    /// A01: Auch die Treffer einer Suche sind alphabetisch nach Titel sortiert.
    /// Ergänzt nach dem Mutation Testing: Stryker hat gezeigt, dass OrderBy durch OrderByDescending
    /// ersetzt werden konnte, ohne dass ein Test fehlschlug.
    /// </summary>
    [Fact]
    public void Search_SearchTermWithSeveralHits_ReturnsHitsSortedByTitle()
    {
        // Arrange
        // Testdaten: normal ("e" kommt bei allen drei Medien im Titel oder Autor vor)
        this.SetupSearchMedia();
        var expectedTitles = new List<string> { "Clean Code", "Heidi", "Momo" };

        // Act
        var result = this.libraryService.Search("e");

        // Assert
        Assert.Equal(expectedTitles, result.Select(m => m.Title).ToList());
    }

    /// <summary>
    /// A01: Ein Suchbegriff ohne Treffer liefert eine leere Liste.
    /// </summary>
    [Fact]
    public void Search_UnknownSearchTerm_ReturnsEmptyList()
    {
        // Arrange
        // Testdaten: abnormal (Begriff, den es nicht gibt)
        this.SetupSearchMedia();

        // Act
        var result = this.libraryService.Search("xyz123");

        // Assert
        Assert.Empty(result);
    }

    #endregion
    #region Ausleihe
    // ---------------------------------------------------------------
    // A02 Ausleihe
    // ---------------------------------------------------------------

    /// <summary>
    /// A02: Ein verfügbares Medium kann ausgeliehen werden. Die Ausleihe wird im Repository gespeichert.
    /// </summary>
    [Fact]
    public void Borrow_AvailableMedium_AddsLoanToRepository()
    {
        // Arrange
        // Testdaten: normal
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);

        // Act
        this.libraryService.Borrow(MemberId, MediumId);

        // Assert
        // Verify: Wurde Add genau einmal mit der richtigen Ausleihe aufgerufen?
        this.loanRepositoryMock.Verify(r => r.Add(It.Is<Loan>(l => l.MemberId == MemberId && l.MediumId == MediumId)), Times.Once);
    }

    /// <summary>
    /// A02: Das Ausleihdatum ist das heutige Datum.
    /// </summary>
    [Fact]
    public void Borrow_AvailableMedium_LoanDateIsToday()
    {
        // Arrange
        // Testdaten: normal
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);

        // Act
        var loan = this.libraryService.Borrow(MemberId, MediumId);

        // Assert
        Assert.Equal(Today, loan.LoanDate);
    }

    /// <summary>
    /// A02: Ein bereits ausgeliehenes Medium kann nicht ausgeliehen werden.
    /// </summary>
    [Fact]
    public void Borrow_MediumAlreadyLoaned_ThrowsLibraryException()
    {
        // Arrange
        // Testdaten: abnormal (Medium ist schon weg)
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(Today.AddDays(10), 0);

        // Act
        Action action = () => this.libraryService.Borrow(MemberId, MediumId);

        // Assert
        Assert.Throws<LibraryException>(action);
    }

    /// <summary>
    /// A02: Wenn das Medium schon ausgeliehen ist, darf keine neue Ausleihe gespeichert werden.
    /// </summary>
    [Fact]
    public void Borrow_MediumAlreadyLoaned_DoesNotAddLoan()
    {
        // Arrange
        // Testdaten: abnormal (Medium ist schon weg)
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(Today.AddDays(10), 0);

        // Act
        // Record.Exception fängt die Exception ab, damit der Test danach weiterläuft.
        Record.Exception(() => this.libraryService.Borrow(MemberId, MediumId));

        // Assert
        // Verify: Add darf nie aufgerufen worden sein.
        this.loanRepositoryMock.Verify(r => r.Add(It.IsAny<Loan>()), Times.Never);
    }

    #endregion
    #region Ausleihlimit
    // ---------------------------------------------------------------
    // A03 Ausleihlimit
    // ---------------------------------------------------------------

    /// <summary>
    /// A03: Erwachsene dürfen höchstens 5, Kinder höchstens 3 Medien gleichzeitig ausgeliehen haben.
    /// Wer das Limit schon erreicht hat, darf nichts mehr ausleihen.
    /// </summary>
    [Theory]
    [InlineData(AdultAge, 5)]  // Testdaten: Grenzwert (Erwachsener hat genau 5 Medien)
    [InlineData(ChildAge, 3)]  // Testdaten: Grenzwert (Kind hat genau 3 Medien)
    [InlineData(16, 5)]        // Testdaten: Grenzwert (16 Jahre = erwachsen)
    [InlineData(15, 3)]        // Testdaten: Grenzwert (15 Jahre = Kind)
    [InlineData(AdultAge, 100)] // Testdaten: extrem (sehr viele Ausleihen)
    public void Borrow_LoanLimitReached_ThrowsLibraryException(int age, int activeLoans)
    {
        // Arrange
        this.SetupMember(age, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoansOfMember(activeLoans);

        // Act
        Action action = () => this.libraryService.Borrow(MemberId, MediumId);

        // Assert
        Assert.Throws<LibraryException>(action);
    }

    /// <summary>
    /// A03: Wer unter dem Limit ist, darf noch ausleihen.
    /// </summary>
    [Theory]
    [InlineData(AdultAge, 4)]  // Testdaten: Grenzwert (Erwachsener, ein Medium unter dem Limit)
    [InlineData(ChildAge, 2)]  // Testdaten: Grenzwert (Kind, ein Medium unter dem Limit)
    [InlineData(16, 4)]        // Testdaten: Grenzwert (16 Jahre = erwachsen, darf das 5. Medium ausleihen)
    [InlineData(AdultAge, 0)]  // Testdaten: normal (noch nichts ausgeliehen)
    public void Borrow_BelowLoanLimit_AddsLoan(int age, int activeLoans)
    {
        // Arrange
        this.SetupMember(age, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoansOfMember(activeLoans);

        // Act
        this.libraryService.Borrow(MemberId, MediumId);

        // Assert
        this.loanRepositoryMock.Verify(r => r.Add(It.IsAny<Loan>()), Times.Once);
    }
    #endregion
    #region Ausleihdauer
    // ---------------------------------------------------------------
    // A04 Ausleihdauer
    // ---------------------------------------------------------------

    /// <summary>
    /// A04: Die Rückgabefrist ist Buch 28 Tage, DVD 7 Tage, Zeitschrift 14 Tage ab heute.
    /// </summary>
    [Theory]
    [InlineData(MediumType.Book, 28)]      // Testdaten: normal
    [InlineData(MediumType.Dvd, 7)]        // Testdaten: normal
    [InlineData(MediumType.Magazine, 14)]  // Testdaten: normal
    public void Borrow_MediumType_DueDateIsLoanPeriodAfterToday(MediumType mediumType, int loanPeriodInDays)
    {
        // Arrange
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(mediumType);

        // Act
        var loan = this.libraryService.Borrow(MemberId, MediumId);

        // Assert
        Assert.Equal(Today.AddDays(loanPeriodInDays), loan.DueDate);
    }

    /// <summary>
    /// A04: Für eine Medienart, die es nicht gibt, gibt es keine Ausleihdauer.
    /// Die Methode wirft dann eine ArgumentOutOfRangeException, statt eine falsche Rückgabefrist zu berechnen.
    /// Ergänzt nach der Code-Coverage-Messung: Das war die einzige nicht getestete Verzweigung der Fachlogik.
    /// </summary>
    [Fact]
    public void GetLoanPeriodInDays_UnknownMediumType_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        // Testdaten: abnormal (99 ist keine gültige Medienart, das Enum kennt nur Book, Dvd und Magazine)
        var unknownMediumType = (MediumType)99;

        // Act
        Action action = () => this.libraryService.GetLoanPeriodInDays(unknownMediumType);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(action);
    }
    #endregion
    #region Verlängerung
    // ---------------------------------------------------------------
    // A05 Verlängerung
    // ---------------------------------------------------------------

    /// <summary>
    /// A05: Die neue Rückgabefrist ist die bisherige Rückgabefrist plus die Ausleihdauer.
    /// </summary>
    [Fact]
    public void Extend_LoanNotOverdue_NewDueDateIsOldDueDatePlusLoanPeriod()
    {
        // Arrange
        // Testdaten: normal (Buch, noch 10 Tage Zeit)
        var oldDueDate = Today.AddDays(10);
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(oldDueDate, 0);

        // Act
        var loan = this.libraryService.Extend(MediumId);

        // Assert
        Assert.Equal(oldDueDate.AddDays(28), loan.DueDate);
    }

    /// <summary>
    /// A05: Nach einer Verlängerung ist die Anzahl Verlängerungen um 1 höher.
    /// </summary>
    [Theory]
    [InlineData(0)]  // Testdaten: normal (erste Verlängerung)
    [InlineData(1)]  // Testdaten: Grenzwert (letzte erlaubte Verlängerung)
    public void Extend_LessThanTwoExtensions_IncreasesExtensionCount(int extensionCount)
    {
        // Arrange
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(Today.AddDays(10), extensionCount);

        // Act
        var loan = this.libraryService.Extend(MediumId);

        // Assert
        Assert.Equal(extensionCount + 1, loan.ExtensionCount);
    }

    /// <summary>
    /// A05: Eine Ausleihe kann höchstens 2 Mal verlängert werden.
    /// </summary>
    [Fact]
    public void Extend_AlreadyExtendedTwice_ThrowsLibraryException()
    {
        // Arrange
        // Testdaten: Grenzwert (genau 2 Verlängerungen)
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(Today.AddDays(10), 2);

        // Act
        Action action = () => this.libraryService.Extend(MediumId);

        // Assert
        Assert.Throws<LibraryException>(action);
    }

    /// <summary>
    /// A05: Überfällige Medien können nicht verlängert werden.
    /// </summary>
    [Fact]
    public void Extend_LoanOverdue_ThrowsLibraryException()
    {
        // Arrange
        // Testdaten: Grenzwert (Rückgabefrist war gestern, also 1 Tag überfällig)
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(Today.AddDays(-1), 0);

        // Act
        Action action = () => this.libraryService.Extend(MediumId);

        // Assert
        Assert.Throws<LibraryException>(action);
    }

    /// <summary>
    /// A05: Am Tag der Rückgabefrist ist das Medium noch nicht überfällig und darf verlängert werden.
    /// </summary>
    [Fact]
    public void Extend_DueToday_IncreasesExtensionCount()
    {
        // Arrange
        // Testdaten: Grenzwert (Rückgabefrist ist heute)
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(Today, 0);

        // Act
        var loan = this.libraryService.Extend(MediumId);

        // Assert
        Assert.Equal(1, loan.ExtensionCount);
    }

    /// <summary>
    /// A05: Ein Medium, das nicht ausgeliehen ist, kann nicht verlängert werden.
    /// </summary>
    [Fact]
    public void Extend_MediumNotLoaned_ThrowsLibraryException()
    {
        // Arrange
        // Testdaten: abnormal (es gibt keine Ausleihe zu diesem Medium)
        this.SetupMedium(MediumType.Book);

        // Act
        Action action = () => this.libraryService.Extend(MediumId);

        // Assert
        Assert.Throws<LibraryException>(action);
    }
    #endregion
    #region Sperre
    // ---------------------------------------------------------------
    // A07 Sperre
    // ---------------------------------------------------------------

    /// <summary>
    /// A07: Mitglieder mit offenen Gebühren von CHF 10.00 oder mehr können nicht ausleihen.
    /// </summary>
    [Theory]
    [InlineData(10.00)]     // Testdaten: Grenzwert (genau CHF 10.00)
    [InlineData(12.50)]     // Testdaten: normal
    [InlineData(100000.00)] // Testdaten: extrem (sehr hohe Gebühren)
    public void Borrow_OpenFeesTenOrMore_ThrowsLibraryException(double openFees)
    {
        // Arrange
        this.SetupMember(AdultAge, (decimal)openFees);
        this.SetupMedium(MediumType.Book);

        // Act
        Action action = () => this.libraryService.Borrow(MemberId, MediumId);

        // Assert
        Assert.Throws<LibraryException>(action);
    }

    /// <summary>
    /// A07: Mitglieder mit weniger als CHF 10.00 offenen Gebühren dürfen ausleihen.
    /// </summary>
    [Theory]
    [InlineData(9.95)]  // Testdaten: Grenzwert (knapp unter CHF 10.00)
    [InlineData(0.00)]  // Testdaten: normal (keine Gebühren)
    public void Borrow_OpenFeesBelowTen_AddsLoan(double openFees)
    {
        // Arrange
        this.SetupMember(AdultAge, (decimal)openFees);
        this.SetupMedium(MediumType.Book);

        // Act
        this.libraryService.Borrow(MemberId, MediumId);

        // Assert
        this.loanRepositoryMock.Verify(r => r.Add(It.IsAny<Loan>()), Times.Once);
    }

    /// <summary>
    /// A07: Mitglieder mit offenen Gebühren von CHF 10.00 oder mehr können nicht verlängern.
    /// </summary>
    [Fact]
    public void Extend_OpenFeesTenOrMore_ThrowsLibraryException()
    {
        // Arrange
        // Testdaten: Grenzwert (genau CHF 10.00)
        this.SetupMember(AdultAge, 10.00m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(Today.AddDays(10), 0);

        // Act
        Action action = () => this.libraryService.Extend(MediumId);

        // Assert
        Assert.Throws<LibraryException>(action);
    }

    /// <summary>
    /// A07: Bei einem gesperrten Mitglied darf keine Ausleihe gespeichert werden.
    /// </summary>
    [Fact]
    public void Borrow_OpenFeesTenOrMore_DoesNotAddLoan()
    {
        // Arrange
        // Testdaten: Grenzwert (genau CHF 10.00)
        this.SetupMember(AdultAge, 10.00m);
        this.SetupMedium(MediumType.Book);

        // Act
        // Record.Exception fängt die Exception ab, damit der Test danach weiterläuft.
        Record.Exception(() => this.libraryService.Borrow(MemberId, MediumId));

        // Assert
        // Verify: Add darf nie aufgerufen worden sein.
        this.loanRepositoryMock.Verify(r => r.Add(It.IsAny<Loan>()), Times.Never);
    }
    #endregion
    #region Rückgabe
    // ---------------------------------------------------------------
    // A08 Rückgabe
    // ---------------------------------------------------------------

    /// <summary>
    /// A08: Bei der Rückgabe wird das Rückgabedatum gesetzt. Damit ist das Medium wieder verfügbar.
    /// </summary>
    [Fact]
    public void Return_LoanedMedium_SetsReturnDateToToday()
    {
        // Arrange
        // Testdaten: normal
        this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Book);
        var loan = this.SetupActiveLoanOfMedium(Today, 0);

        // Act
        this.libraryService.Return(MediumId);

        // Assert
        Assert.Equal(Today, loan.ReturnDate);
    }

    /// <summary>
    /// A08: Eine Mahngebühr wird dem Konto des Mitglieds belastet.
    /// Der FeeCalculator ist ein Mock, der immer CHF 2.50 zurückgibt.
    /// </summary>
    [Fact]
    public void Return_FeeCalculated_AddsFeeToOpenFeesOfMember()
    {
        // Arrange
        // Testdaten: normal (Mitglied hat schon CHF 1.00 offen, dazu kommen CHF 2.50)
        var member = this.SetupMember(AdultAge, 1.00m);
        this.SetupMedium(MediumType.Book);
        this.SetupActiveLoanOfMedium(Today.AddDays(-5), 0);
        // Setup mit Rückgabewert: Egal mit welchen Werten aufgerufen wird, die Gebühr ist 2.50.
        this.feeCalculatorMock
            .Setup(f => f.CalculateFee(It.IsAny<Loan>(), It.IsAny<Member>(), It.IsAny<MediumType>(), It.IsAny<DateOnly>()))
            .Returns(2.50m);

        // Act
        this.libraryService.Return(MediumId);

        // Assert
        Assert.Equal(3.50m, member.OpenFees);
    }

    /// <summary>
    /// A08: Der LibraryService muss den FeeCalculator mit den richtigen Werten aufrufen
    /// (richtige Ausleihe, richtiges Mitglied, richtige Medienart, heutiges Datum).
    /// </summary>
    [Fact]
    public void Return_LoanedMedium_CallsFeeCalculatorWithTodayAsReturnDate()
    {
        // Arrange
        // Testdaten: normal
        var member = this.SetupMember(AdultAge, 0m);
        this.SetupMedium(MediumType.Dvd);
        var loan = this.SetupActiveLoanOfMedium(Today.AddDays(-3), 0);

        // Act
        this.libraryService.Return(MediumId);

        // Assert
        // Verify: CalculateFee wurde genau einmal mit genau diesen Werten aufgerufen.
        this.feeCalculatorMock.Verify(f => f.CalculateFee(loan, member, MediumType.Dvd, Today), Times.Once);
    }

    /// <summary>
    /// A08: Ein Medium, das nicht ausgeliehen ist, kann nicht zurückgegeben werden.
    /// </summary>
    [Fact]
    public void Return_MediumNotLoaned_ThrowsLibraryException()
    {
        // Arrange
        // Testdaten: abnormal (es gibt keine Ausleihe zu diesem Medium)
        this.SetupMedium(MediumType.Book);

        // Act
        Action action = () => this.libraryService.Return(MediumId);

        // Assert
        Assert.Throws<LibraryException>(action);
    }

    /// <summary>
    /// A08: Ist das Medium nicht ausgeliehen, darf auch keine Mahngebühr berechnet werden.
    /// </summary>
    [Fact]
    public void Return_MediumNotLoaned_DoesNotCallFeeCalculator()
    {
        // Arrange
        // Testdaten: abnormal (es gibt keine Ausleihe zu diesem Medium)
        this.SetupMedium(MediumType.Book);

        // Act
        // Record.Exception fängt die Exception ab, damit der Test danach weiterläuft.
        Record.Exception(() => this.libraryService.Return(MediumId));

        // Assert
        // Verify: CalculateFee darf nie aufgerufen worden sein.
        this.feeCalculatorMock.Verify(
            f => f.CalculateFee(It.IsAny<Loan>(), It.IsAny<Member>(), It.IsAny<MediumType>(), It.IsAny<DateOnly>()),
            Times.Never);
    }
    #endregion
    #region Fehlerbehandlung
    // ---------------------------------------------------------------
    // A09 Fehlerbehandlung (in der Fachlogik: KeyNotFoundException)
    // ---------------------------------------------------------------

    /// <summary>
    /// A09: Eine unbekannte Mitgliedsnummer führt in der Fachlogik zu einer KeyNotFoundException.
    /// </summary>
    [Fact]
    public void Borrow_UnknownMember_ThrowsKeyNotFoundException()
    {
        // Arrange
        // Testdaten: abnormal (Mitglied 999 gibt es nicht, der Mock liefert null)
        this.SetupMedium(MediumType.Book);

        // Act
        Action action = () => this.libraryService.Borrow(UnknownId, MediumId);

        // Assert
        Assert.Throws<KeyNotFoundException>(action);
    }

    /// <summary>
    /// A09: Eine unbekannte Mediennummer führt in der Fachlogik zu einer KeyNotFoundException.
    /// </summary>
    [Fact]
    public void Borrow_UnknownMedium_ThrowsKeyNotFoundException()
    {
        // Arrange
        // Testdaten: abnormal (Medium 999 gibt es nicht, der Mock liefert null)
        this.SetupMember(AdultAge, 0m);

        // Act
        Action action = () => this.libraryService.Borrow(MemberId, UnknownId);

        // Assert
        Assert.Throws<KeyNotFoundException>(action);
    }

    /// <summary>
    /// A09: Die Seite «Ausleihe» fragt zuerst mit FindMember nach dem Mitglied. Bei einer unbekannten Nummer
    /// muss null zurückkommen, damit die Seite eine Meldung anzeigt statt einer Fehlerseite.
    /// </summary>
    [Fact]
    public void FindMember_UnknownMemberNumber_ReturnsNull()
    {
        // Arrange
        // Testdaten: abnormal (es gibt nur Mitglied 1, Mitglied 999 gibt es nicht)
        this.SetupMember(AdultAge, 0m);

        // Act
        var member = this.libraryService.FindMember(UnknownId);

        // Assert
        Assert.Null(member);
    }

    /// <summary>
    /// A09: Die Weboberfläche zeigt den Text der KeyNotFoundException als Fehlermeldung an.
    /// Der Text muss darum verständlich sein und die unbekannte Mediennummer nennen.
    /// </summary>
    [Fact]
    public void Borrow_UnknownMedium_ExceptionMessageNamesMediumNumber()
    {
        // Arrange
        // Testdaten: abnormal (Medium 999 gibt es nicht, der Mock liefert null)
        this.SetupMember(AdultAge, 0m);

        // Act
        var exception = Record.Exception(() => this.libraryService.Borrow(MemberId, UnknownId));

        // Assert
        Assert.Equal("Medium 999 existiert nicht.", exception?.Message);
    }
    #endregion
    #region Mitgliederkonto
    // ---------------------------------------------------------------
    // A10 Mitgliederkonto
    // ---------------------------------------------------------------

    /// <summary>
    /// A10: Das Mitgliederkonto zeigt alle aktiven Ausleihen. GetActiveLoans muss sie aus dem Repository liefern.
    /// Ergänzt nach dem Mutation Testing: Stryker hat gezeigt, dass GetActiveLoans von keinem Unit Test ausgeführt wurde.
    /// </summary>
    [Fact]
    public void GetActiveLoans_MemberWithTwoLoans_ReturnsBothLoans()
    {
        // Arrange
        // Testdaten: normal (Mitglied hat 2 aktive Ausleihen, eine davon ist überfällig)
        var loans = new List<Loan>
        {
            new Loan { MemberId = MemberId, MediumId = 101, DueDate = Today.AddDays(5) },
            new Loan { MemberId = MemberId, MediumId = 201, DueDate = Today.AddDays(-2) }
        };
        // Setup mit Rückgabewert: Der Ausleihen-Mock liefert für dieses Mitglied genau diese 2 Ausleihen.
        this.loanRepositoryMock.Setup(r => r.GetActiveByMember(MemberId)).Returns(loans);

        // Act
        var result = this.libraryService.GetActiveLoans(MemberId);

        // Assert
        Assert.Equal(loans, result);
    }
    #endregion
    #region Hilfsmethoden
    // ---------------------------------------------------------------
    // Hilfsmethoden: richten die Mocks für einen Test ein
    // ---------------------------------------------------------------

    /// <summary>
    /// Setup: Der Mitglieder-Mock gibt für MemberId ein Mitglied mit diesem Alter und diesen Gebühren zurück.
    /// </summary>
    private Member SetupMember(int age, decimal openFees)
    {
        var member = new Member { Id = MemberId, Name = "Test Mitglied", Age = age, OpenFees = openFees };
        this.memberRepositoryMock.Setup(r => r.GetById(MemberId)).Returns(member);
        return member;
    }

    /// <summary>
    /// Setup: Der Medien-Mock gibt für MediumId ein Medium dieser Art zurück.
    /// </summary>
    private void SetupMedium(MediumType mediumType)
    {
        var medium = new Medium { Id = MediumId, Title = "Testmedium", Author = "Test Autor", Type = mediumType };
        this.mediumRepositoryMock.Setup(r => r.GetById(MediumId)).Returns(medium);
    }

    /// <summary>
    /// Setup: Der Ausleihen-Mock meldet, dass das Mitglied so viele aktive Ausleihen hat.
    /// </summary>
    private void SetupActiveLoansOfMember(int count)
    {
        var loans = new List<Loan>();
        for (var i = 0; i < count; i++)
        {
            loans.Add(new Loan { MemberId = MemberId });
        }

        this.loanRepositoryMock.Setup(r => r.GetActiveByMember(MemberId)).Returns(loans);
    }

    /// <summary>
    /// Setup: Der Ausleihen-Mock meldet, dass MediumId zurzeit von MemberId ausgeliehen ist.
    /// </summary>
    private Loan SetupActiveLoanOfMedium(DateOnly dueDate, int extensionCount)
    {
        var loan = new Loan { MemberId = MemberId, MediumId = MediumId, DueDate = dueDate, ExtensionCount = extensionCount };
        this.loanRepositoryMock.Setup(r => r.GetActiveByMedium(MediumId)).Returns(loan);
        return loan;
    }

    /// <summary>
    /// Setup: Der Medien-Mock gibt drei Medien für die Suchtests zurück (absichtlich nicht sortiert).
    /// </summary>
    private void SetupSearchMedia()
    {
        var media = new List<Medium>
        {
            new Medium { Id = 1, Title = "Momo", Author = "Michael Ende" },
            new Medium { Id = 2, Title = "Heidi", Author = "Johanna Spyri" },
            new Medium { Id = 3, Title = "Clean Code", Author = "Robert C. Martin" }
        };
        this.mediumRepositoryMock.Setup(r => r.GetAll()).Returns(media);
    }
    #endregion
}
