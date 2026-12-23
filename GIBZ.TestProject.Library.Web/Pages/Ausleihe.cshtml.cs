using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

public class AusleiheModel : PageModel
{
    private readonly LibraryService libraryService;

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

    public void OnGet()
    {
    }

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
        catch (LibraryException ex)
        {
            this.Error = ex.Message;
        }

        return this.Page();
    }
}
