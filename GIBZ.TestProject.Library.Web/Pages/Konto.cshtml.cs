using GIBZ.TestProject.Library.Core.Models;
using GIBZ.TestProject.Library.Core.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GIBZ.TestProject.Library.Web.Pages;

public class KontoModel : PageModel
{
    private readonly LibraryService libraryService;
    private readonly IDateProvider dateProvider;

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

    public string TitleOf(int mediumId) => this.libraryService.FindMedium(mediumId)?.Title ?? "?";

    public int DaysOverdue(Loan loan) => Math.Max(0, this.dateProvider.Today.DayNumber - loan.DueDate.DayNumber);
}
