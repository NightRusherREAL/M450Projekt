using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

public class VerlaengerungModel : PageModel
{
    private readonly LibraryService libraryService;

    public VerlaengerungModel(LibraryService libraryService)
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
