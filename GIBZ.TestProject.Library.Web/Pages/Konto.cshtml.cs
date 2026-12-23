using GIBZ.TestProject.Library.Core.Models;
using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

/// <summary>
/// Seite «Mitgliederkonto»: Zeigt Daten, Gebühren und aktive Ausleihen eines Mitglieds (A10).
/// </summary>
public class KontoModel : PageModel
{
    private readonly LibraryService libraryService;
    private readonly IDateProvider dateProvider;

    /// <summary>
    /// Bekommt LibraryService und IDateProvider über Dependency Injection.
    /// </summary>
    public KontoModel(LibraryService libraryService, IDateProvider dateProvider)
    {
        this.libraryService = libraryService;
        this.dateProvider = dateProvider;
    }

    [BindProperty(SupportsGet = true)]
    public int? MemberId { get; set; }

    public Member? Member { get; private set; }

    public IReadOnlyList<Loan> Loans { get; private set; } = new List<Loan>();

    public string? Error { get; private set; }

    /// <summary>
    /// Lädt das Mitglied und seine aktiven Ausleihen. Bei unbekannter Nummer wird eine Fehlermeldung gesetzt.
    /// </summary>
    public void OnGet()
    {
        if (this.MemberId == null)
        {
            return;
        }

        this.Member = this.libraryService.FindMember(this.MemberId.Value);
        if (this.Member == null)
        {
            this.Error = $"Mitglied {this.MemberId} existiert nicht.";
            return;
        }

        this.Loans = this.libraryService.GetActiveLoans(this.Member.Id);
    }

    /// <summary>
    /// Hilfsmethode für die Tabelle: Titel zu einer Mediennummer.
    /// </summary>
    public string TitleOf(int mediumId) => this.libraryService.FindMedium(mediumId)?.Title ?? "?";

    /// <summary>
    /// Hilfsmethode für die Tabelle: Anzahl Tage, die eine Ausleihe überfällig ist (mindestens 0).
    /// </summary>
    public int DaysOverdue(Loan loan) => Math.Max(0, this.dateProvider.Today.DayNumber - loan.DueDate.DayNumber);
}
