using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

public class RueckgabeModel : PageModel
{
    private readonly LibraryService libraryService;

    public RueckgabeModel(LibraryService libraryService)
    {
        this.libraryService = libraryService;
    }

    [BindProperty]
    public int MediumId { get; set; }

    public string? Success { get; private set; }

    public string? Error { get; private set; }

    public void OnGet()
    {
    }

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
