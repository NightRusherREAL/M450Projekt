using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

/// <summary>
/// Seite «Ausleihe»: Ein Mitglied leiht ein Medium aus (A02).
/// </summary>
public class AusleiheModel : PageModel
{
    private readonly LibraryService libraryService;

    /// <summary>
    /// Bekommt den LibraryService über Dependency Injection.
    /// </summary>
    public AusleiheModel(LibraryService libraryService)
    {
        this.libraryService = libraryService;
    }

    [BindProperty]
    public int MemberId { get; set; }

    [BindProperty]
    public int MediumId { get; set; }

    public string? Success { get; private set; }

    public string? Error { get; private set; }

    /// <summary>
    /// Wird beim Öffnen der Seite aufgerufen. Zeigt nur das leere Formular an.
    /// </summary>
    public void OnGet()
    {
    }

    /// <summary>
    /// Wird beim Klick auf «Ausleihen» aufgerufen. Leiht das Medium aus und
    /// zeigt eine Erfolgs- oder Fehlermeldung an.
    /// </summary>
    public IActionResult OnPost()
    {
        var member = this.libraryService.FindMember(this.MemberId);
        if (member == null)
        {
            this.Error = $"Mitglied {this.MemberId} existiert nicht.";
            return this.Page();
        }

        try
        {
            var loan = this.libraryService.Borrow(this.MemberId, this.MediumId);
            var medium = this.libraryService.FindMedium(this.MediumId);
            this.Success = $"«{medium?.Title}» wurde an {member.Name} ausgeliehen. Rückgabe bis {loan.DueDate:dd.MM.yyyy}.";
        }
        catch (Exception ex) when (ex is LibraryException or KeyNotFoundException)
        {
            this.Error = ex.Message;
        }

        return this.Page();
    }
}
