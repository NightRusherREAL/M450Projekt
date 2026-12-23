using GIBZ.TestProject.Library.Core.Models;
using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

/// <summary>
/// Startseite «Mediensuche»: Sucht Medien nach Titel oder Autor (A01).
/// </summary>
public class IndexModel : PageModel
{
    private readonly LibraryService libraryService;

    /// <summary>
    /// Bekommt den LibraryService über Dependency Injection.
    /// </summary>
    public IndexModel(LibraryService libraryService)
    {
        this.libraryService = libraryService;
    }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    public IReadOnlyList<Medium> Results { get; private set; } = new List<Medium>();

    /// <summary>
    /// Wird beim Öffnen der Seite und beim Suchen aufgerufen. Füllt die Trefferliste.
    /// </summary>
    public void OnGet()
    {
        this.Results = this.libraryService.Search(this.SearchTerm);
    }

    /// <summary>
    /// Hilfsmethode für die Tabelle: Ist das Medium verfügbar?
    /// </summary>
    public bool IsAvailable(int mediumId) => this.libraryService.IsAvailable(mediumId);

    /// <summary>
    /// Übersetzt die Medienart in einen deutschen Text für die Anzeige.
    /// </summary>
    public static string TypeName(MediumType type) => type switch
    {
        MediumType.Book => "Buch",
        MediumType.Dvd => "DVD",
        MediumType.Magazine => "Zeitschrift",
        _ => type.ToString()
    };
}
