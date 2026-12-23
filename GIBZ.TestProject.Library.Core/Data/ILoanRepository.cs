using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

public interface ILoanRepository
{
    IReadOnlyList<Loan> GetActiveByMember(int memberId);

    Loan? GetActiveByMedium(int mediumId);

    void Add(Loan loan);
}
