using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

/// <summary>
/// Seite «Verlängerung»: Die Ausleihe eines Mediums wird verlängert (A05).
/// </summary>
public class VerlaengerungModel : PageModel
{
    private readonly LibraryService libraryService;

    /// <summary>
    /// Bekommt den LibraryService über Dependency Injection.
    /// </summary>
    public VerlaengerungModel(LibraryService libraryService)
    {
        this.libraryService = libraryService;
    }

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
    /// Wird beim Klick auf «Verlängern» aufgerufen. Verlängert die Ausleihe
    /// und zeigt die neue Rückgabefrist oder eine Fehlermeldung an.
    /// </summary>
    public IActionResult OnPost()
    {
        try
        {
            var loan = this.libraryService.Extend(this.MediumId);
            this.Success = $"Verlängert. Neue Rückgabe bis {loan.DueDate:dd.MM.yyyy} ({loan.ExtensionCount}. Verlängerung).";
        }
        catch (Exception ex) when (ex is LibraryException or KeyNotFoundException)
        {
            this.Error = ex.Message;
        }

        return this.Page();
    }
}
