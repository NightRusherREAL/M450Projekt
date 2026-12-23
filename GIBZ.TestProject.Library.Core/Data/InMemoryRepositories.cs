using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

public class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> members;

    public InMemoryMemberRepository(IEnumerable<Member> members)
    {
        this.members = members.ToList();
    }

    public Member? GetById(int id)
    {
        return this.members.FirstOrDefault(m => m.Id == id);
    }
}

public class InMemoryMediumRepository : IMediumRepository
{
    private readonly List<Medium> media;

    public InMemoryMediumRepository(IEnumerable<Medium> media)
    {
        this.media = media.ToList();
    }

    public Medium? GetById(int id)
    {
        return this.media.FirstOrDefault(m => m.Id == id);
    }

    public IReadOnlyList<Medium> GetAll()
    {
        return this.media;
    }
}

public class InMemoryLoanRepository : ILoanRepository
{
    private readonly List<Loan> loans;

    public InMemoryLoanRepository(IEnumerable<Loan> loans)
    {
        this.loans = loans.ToList();
    }

    public IReadOnlyList<Loan> GetActiveByMember(int memberId)
    {
        return this.loans.Where(l => l.MemberId == memberId && l.IsActive).ToList();
    }

    public Loan? GetActiveByMedium(int mediumId)
    {
        return this.loans.FirstOrDefault(l => l.MediumId == mediumId && l.IsActive);
    }

    public void Add(Loan loan)
    {
        loan.Id = this.loans.Count == 0 ? 1 : this.loans.Max(l => l.Id) + 1;
        this.loans.Add(loan);
    }
}
