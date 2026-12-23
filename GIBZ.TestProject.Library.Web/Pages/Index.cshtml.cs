using GIBZ.TestProject.Library.Core.Models;
using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

public class IndexModel : PageModel
{
    private readonly LibraryService libraryService;

    public IndexModel(LibraryService libraryService)
    {
        this.libraryService = libraryService;
    }

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    public IReadOnlyList<Medium> Results { get; private set; } = new List<Medium>();

    public void OnGet()
    {
        this.Results = this.libraryService.Search(this.SearchTerm);
    }

    public bool IsAvailable(int mediumId) => this.libraryService.IsAvailable(mediumId);

    public static string TypeName(MediumType type) => type switch
    {
        MediumType.Book => "Buch",
        MediumType.Dvd => "DVD",
        MediumType.Magazine => "Zeitschrift",
        _ => type.ToString()
    };
}
