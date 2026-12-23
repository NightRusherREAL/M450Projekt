using GIBZ.TestProject.Library.AcceptanceTests.Support;
using GIBZ.TestProject.Library.Core.Data;
using GIBZ.TestProject.Library.Core.Models;
using GIBZ.TestProject.Library.Core.Services;
using Reqnroll;

namespace GIBZ.TestProject.Library.AcceptanceTests.StepDefinitions;

/// <summary>
/// Step-Definitionen für alle Feature-Dateien.
/// Jeder Satz im Gherkin (Angenommen / Wenn / Dann) wird hier mit einer Methode verknüpft.
/// Die Platzhalter {int}, {string} und {decimal} sind Parameter. Dadurch können die
/// gleichen Steps in mehreren Szenarien mit verschiedenen Werten wiederverwendet werden.
/// Reqnroll erstellt für jedes Szenario ein neues Objekt dieser Klasse, d.h. jedes Szenario startet frisch.
/// </summary>
[Binding]
public class LibrarySteps
{
    // Fixes "heutiges" Datum für alle Szenarien.
    private static readonly DateOnly Today = new DateOnly(2027, 1, 20);

    private readonly InMemoryLoanRepository loanRepository;
    private readonly LibraryService libraryService;

    // Hier merken wir uns die Ergebnisse aus den "Wenn"-Steps, damit die "Dann"-Steps sie prüfen können.
    private IReadOnlyList<Medium> searchResults = new List<Medium>();
    private Loan? lastLoan;
    private decimal lastFee;
    private LibraryException? lastError;

    /// <summary>
    /// Baut für jedes Szenario eine frische Bibliothek auf: echte Fachlogik mit den Mitgliedern und Medien
    /// aus SeedData, aber ohne Ausleihen und mit einem fixen Datum.
    /// </summary>
    public LibrarySteps()
    {
        var memberRepository = new InMemoryMemberRepository(SeedData.CreateMembers());
        var mediumRepository = new InMemoryMediumRepository(SeedData.CreateMedia());
        this.loanRepository = new InMemoryLoanRepository(new List<Loan>());

        this.libraryService = new LibraryService(
            memberRepository,
            mediumRepository,
            this.loanRepository,
            new FeeCalculator(),
            new FixedDateProvider(Today));
    }

    // ---------------------------------------------------------------
    // Angenommen (Given): Ausgangslage herstellen
    // ---------------------------------------------------------------

    /// <summary>Leiht ein Medium aus. Muss klappen, sonst schlägt das Szenario fehl.</summary>
    [Given("Mitglied {int} hat das Medium {int} ausgeliehen")]
    public void GivenMemberHasBorrowedMedium(int memberId, int mediumId)
    {
        this.lastLoan = this.libraryService.Borrow(memberId, mediumId);
    }

    /// <summary>
    /// Erstellt direkt im Repository so viele Ausleihen für das Mitglied.
    /// Es werden erfundene Mediennummern (9001, 9002, ...) verwendet, damit die echten Medien frei bleiben.
    /// </summary>
    [Given("Mitglied {int} hat {int} Medien ausgeliehen")]
    public void GivenMemberHasBorrowedNumberOfMedia(int memberId, int count)
    {
        for (var i = 1; i <= count; i++)
        {
            this.loanRepository.Add(new Loan { MemberId = memberId, MediumId = 9000 + i, LoanDate = Today, DueDate = Today.AddDays(28) });
        }
    }

    /// <summary>
    /// Erstellt direkt im Repository eine Ausleihe, deren Rückgabefrist vor einigen Tagen war (0 = heute).
    /// </summary>
    [Given("Mitglied {int} hat das Medium {int} ausgeliehen und die Rückgabefrist war vor {int} Tagen")]
    public void GivenMemberHasBorrowedMediumWithDueDateInThePast(int memberId, int mediumId, int daysAgo)
    {
        var dueDate = Today.AddDays(-daysAgo);
        this.loanRepository.Add(new Loan { MemberId = memberId, MediumId = mediumId, LoanDate = dueDate.AddDays(-28), DueDate = dueDate });
    }

    // ---------------------------------------------------------------
    // Wenn (When): die Aktion ausführen
    // ---------------------------------------------------------------

    /// <summary>Sucht Medien mit dem Suchbegriff.</summary>
    [When("ich nach {string} suche")]
    public void WhenISearchFor(string searchTerm)
    {
        this.searchResults = this.libraryService.Search(searchTerm);
    }

    /// <summary>Versucht ein Medium auszuleihen. Eine LibraryException wird gemerkt statt abgebrochen.</summary>
    [When("Mitglied {int} das Medium {int} ausleiht")]
    public void WhenMemberBorrowsMedium(int memberId, int mediumId)
    {
        try
        {
            this.lastLoan = this.libraryService.Borrow(memberId, mediumId);
        }
        catch (LibraryException ex)
        {
            this.lastError = ex;
        }
    }

    /// <summary>Versucht eine Ausleihe zu verlängern. Eine LibraryException wird gemerkt statt abgebrochen.</summary>
    [When("das Medium {int} verlängert wird")]
    public void WhenMediumIsExtended(int mediumId)
    {
        try
        {
            this.lastLoan = this.libraryService.Extend(mediumId);
        }
        catch (LibraryException ex)
        {
            this.lastError = ex;
        }
    }

    /// <summary>Gibt ein Medium zurück und merkt sich die Mahngebühr.</summary>
    [When("das Medium {int} zurückgegeben wird")]
    public void WhenMediumIsReturned(int mediumId)
    {
        this.lastFee = this.libraryService.Return(mediumId);
    }

    // ---------------------------------------------------------------
    // Dann (Then): das Ergebnis prüfen
    // ---------------------------------------------------------------

    /// <summary>Prüft die Anzahl Suchtreffer.</summary>
    [Then("erhalte ich {int} Treffer")]
    public void ThenIGetNumberOfResults(int expectedCount)
    {
        Assert.Equal(expectedCount, this.searchResults.Count);
    }

    /// <summary>Prüft den Titel des ersten Suchtreffers (zeigt, dass nach Titel sortiert wird).</summary>
    [Then("der erste Treffer ist {string}")]
    public void ThenTheFirstResultIs(string expectedTitle)
    {
        Assert.Equal(expectedTitle, this.searchResults[0].Title);
    }

    /// <summary>Prüft, dass die Ausleihe bzw. Verlängerung ohne Fehler geklappt hat.</summary>
    [Then("wird die Ausleihe/Verlängerung ausgeführt")]
    public void ThenTheActionSucceeds()
    {
        Assert.Null(this.lastError);
    }

    /// <summary>Prüft, dass die Ausleihe bzw. Verlängerung mit einer LibraryException abgelehnt wurde.</summary>
    [Then("wird die Ausleihe/Verlängerung abgelehnt")]
    public void ThenTheActionIsRejected()
    {
        Assert.NotNull(this.lastError);
    }

    /// <summary>Prüft die Rückgabefrist der letzten Ausleihe (Anzahl Tage ab heute).</summary>
    [Then("die Rückgabefrist ist in {int} Tagen")]
    public void ThenTheDueDateIsInDays(int days)
    {
        Assert.Equal(Today.AddDays(days), this.lastLoan!.DueDate);
    }

    /// <summary>Prüft die Mahngebühr der letzten Rückgabe.</summary>
    [Then("beträgt die Mahngebühr CHF {decimal}")]
    public void ThenTheFeeIs(decimal expectedFee)
    {
        Assert.Equal(expectedFee, this.lastFee);
    }

    /// <summary>Prüft, dass das Medium nach der Rückgabe wieder ausgeliehen werden kann.</summary>
    [Then("das Medium {int} ist wieder verfügbar")]
    public void ThenTheMediumIsAvailableAgain(int mediumId)
    {
        Assert.True(this.libraryService.IsAvailable(mediumId));
    }
}
