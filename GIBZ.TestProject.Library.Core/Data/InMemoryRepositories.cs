using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

/// <summary>
/// Speichert die Mitglieder in einer Liste im Arbeitsspeicher (keine Datenbank).
/// </summary>
public class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> members;

    /// <summary>Erstellt das Repository mit den übergebenen Mitgliedern.</summary>
    public InMemoryMemberRepository(IEnumerable<Member> members)
    {
        this.members = members.ToList();
    }

    /// <summary>Sucht das Mitglied mit der passenden Nummer.</summary>
    public Member? GetById(int id)
    {
        return this.members.FirstOrDefault(m => m.Id == id);
    }
}

/// <summary>
/// Speichert die Medien in einer Liste im Arbeitsspeicher (keine Datenbank).
/// </summary>
public class InMemoryMediumRepository : IMediumRepository
{
    private readonly List<Medium> media;

    /// <summary>Erstellt das Repository mit den übergebenen Medien.</summary>
    public InMemoryMediumRepository(IEnumerable<Medium> media)
    {
        this.media = media.ToList();
    }

    /// <summary>Sucht das Medium mit der passenden Nummer.</summary>
    public Medium? GetById(int id)
    {
        return this.media.FirstOrDefault(m => m.Id == id);
    }

    /// <summary>Gibt alle Medien zurück.</summary>
    public IReadOnlyList<Medium> GetAll()
    {
        return this.media;
    }
}

/// <summary>
/// Speichert die Ausleihen in einer Liste im Arbeitsspeicher (keine Datenbank).
/// </summary>
public class InMemoryLoanRepository : ILoanRepository
{
    private readonly List<Loan> loans;

    /// <summary>Erstellt das Repository mit den übergebenen Ausleihen.</summary>
    public InMemoryLoanRepository(IEnumerable<Loan> loans)
    {
        this.loans = loans.ToList();
    }

    /// <summary>Gibt alle aktiven (nicht zurückgegebenen) Ausleihen eines Mitglieds zurück.</summary>
    public IReadOnlyList<Loan> GetActiveByMember(int memberId)
    {
        return this.loans.Where(l => l.MemberId == memberId && l.IsActive).ToList();
    }

    /// <summary>Gibt die aktive Ausleihe eines Mediums zurück oder null.</summary>
    public Loan? GetActiveByMedium(int mediumId)
    {
        return this.loans.FirstOrDefault(l => l.MediumId == mediumId && l.IsActive);
    }

    /// <summary>Gibt der Ausleihe die nächste freie Nummer und speichert sie in der Liste.</summary>
    public void Add(Loan loan)
    {
        loan.Id = this.loans.Count == 0 ? 1 : this.loans.Max(l => l.Id) + 1;
        this.loans.Add(loan);
    }
}
