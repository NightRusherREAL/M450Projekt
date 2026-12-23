using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

/// <summary>
/// Zugriff auf die gespeicherten Ausleihen.
/// </summary>
public interface ILoanRepository
{
    /// <summary>Alle noch nicht zurückgegebenen Ausleihen eines Mitglieds.</summary>
    IReadOnlyList<Loan> GetActiveByMember(int memberId);

    /// <summary>Die aktive Ausleihe eines Mediums oder null, wenn das Medium verfügbar ist.</summary>
    Loan? GetActiveByMedium(int mediumId);

    /// <summary>Speichert eine neue Ausleihe.</summary>
    void Add(Loan loan);
}
