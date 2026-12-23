namespace GIBZ.TestProject.Library.Core.Models;

public class Loan
{
    public int Id { get; set; }

    public int MemberId { get; set; }

    public int MediumId { get; set; }

    public DateOnly LoanDate { get; set; }

    public DateOnly DueDate { get; set; }

    public int ExtensionCount { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public bool IsActive => this.ReturnDate == null;
}
