using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

/// <summary>
/// Seite «Rückgabe»: Ein Medium wird zurückgegeben (A08).
/// </summary>
public class RueckgabeModel : PageModel
{
    private readonly LibraryService libraryService;

    /// <summary>
    /// Bekommt den LibraryService über Dependency Injection.
    /// </summary>
    public RueckgabeModel(LibraryService libraryService)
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
    /// Wird beim Klick auf «Zurückgeben» aufgerufen. Nimmt das Medium zurück
    /// und zeigt die Mahngebühr oder eine Fehlermeldung an.
    /// </summary>
    public IActionResult OnPost()
    {
        try
        {
            var fee = this.libraryService.Return(this.MediumId);
            this.Success = fee > 0
                ? $"Medium zurückgenommen. Mahngebühr: CHF {fee:0.00}."
                : "Medium zurückgenommen. Keine Mahngebühr.";
        }
        catch (Exception ex) when (ex is LibraryException or KeyNotFoundException)
        {
            this.Error = ex.Message;
        }

        return this.Page();
    }
}
