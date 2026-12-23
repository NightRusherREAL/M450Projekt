using GIBZ.TestProject.Library.Core.Data;
using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Die Fachlogik der Bibliothek: Suchen, Ausleihen, Verlängern und Zurückgeben.
/// Alle Abhängigkeiten kommen über den Konstruktor (Dependency Injection), damit man sie in Tests durch Mocks ersetzen kann.
/// </summary>
public class LibraryService
{
    private const int MaxLoansAdult = 5;
    private const int MaxLoansChild = 3;
    private const int MaxExtensions = 2;
    private const decimal FeeLimit = 10.00m;

    private readonly IMemberRepository memberRepository;
    private readonly IMediumRepository mediumRepository;
    private readonly ILoanRepository loanRepository;
    private readonly IFeeCalculator feeCalculator;
    private readonly IDateProvider dateProvider;

    /// <summary>
    /// Speichert die übergebenen Abhängigkeiten (Repositories, Gebührenrechner, Datum) in Feldern.
    /// </summary>
    public LibraryService(
        IMemberRepository memberRepository,
        IMediumRepository mediumRepository,
        ILoanRepository loanRepository,
        IFeeCalculator feeCalculator,
        IDateProvider dateProvider)
    {
        this.memberRepository = memberRepository;
        this.mediumRepository = mediumRepository;
        this.loanRepository = loanRepository;
        this.feeCalculator = feeCalculator;
        this.dateProvider = dateProvider;
    }

    /// <summary>
    /// Sucht Medien nach Titel oder Autor und gibt sie nach Titel sortiert zurück (A01).
    /// Ein leerer Suchbegriff liefert alle Medien.
    /// </summary>
    public IReadOnlyList<Medium> Search(string? searchTerm)
    {
        var media = this.mediumRepository.GetAll();

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return media.OrderBy(m => m.Title).ToList();
        }

        return media
            .Where(m => m.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || m.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Title)
            .ToList();
    }

    /// <summary>
    /// True, wenn das Medium im Moment nicht ausgeliehen ist.
    /// </summary>
    public bool IsAvailable(int mediumId)
    {
        return this.loanRepository.GetActiveByMedium(mediumId) == null;
    }

    /// <summary>
    /// Gibt das Mitglied zurück oder null, wenn die Nummer unbekannt ist.
    /// </summary>
    public Member? FindMember(int memberId)
    {
        return this.memberRepository.GetById(memberId);
    }

    /// <summary>
    /// Gibt das Medium zurück oder null, wenn die Nummer unbekannt ist.
    /// </summary>
    public Medium? FindMedium(int mediumId)
    {
        return this.mediumRepository.GetById(mediumId);
    }

    /// <summary>
    /// Gibt alle aktiven Ausleihen eines Mitglieds zurück (für das Mitgliederkonto, A10).
    /// </summary>
    public IReadOnlyList<Loan> GetActiveLoans(int memberId)
    {
        return this.loanRepository.GetActiveByMember(memberId);
    }

    /// <summary>
    /// Gibt die Ausleihdauer in Tagen für eine Medienart zurück (A04).
    /// </summary>
    public int GetLoanPeriodInDays(MediumType mediumType)
    {
        return mediumType switch
        {
            MediumType.Book => 28,
            MediumType.Dvd => 7,
            MediumType.Magazine => 14,
            _ => throw new ArgumentOutOfRangeException(nameof(mediumType))
        };
    }

    /// <summary>
    /// Leiht ein Medium an ein Mitglied aus (A02). Prüft vorher Sperre (A07),
    /// Verfügbarkeit (A02) und Ausleihlimit (A03) und berechnet die Rückgabefrist (A04).
    /// </summary>
    public Loan Borrow(int memberId, int mediumId)
    {
        var member = this.GetMemberOrThrow(memberId);
        var medium = this.GetMediumOrThrow(mediumId);

        if (IsBlocked(member))
        {
            throw new LibraryException($"Ausleihe nicht möglich: offene Gebühren von CHF {member.OpenFees:0.00}.");
        }

        if (!this.IsAvailable(mediumId))
        {
            throw new LibraryException($"Das Medium «{medium.Title}» ist bereits ausgeliehen.");
        }

        var activeLoans = this.loanRepository.GetActiveByMember(memberId);
        var maxLoans = member.IsChild ? MaxLoansChild : MaxLoansAdult;

        if (activeLoans.Count >= maxLoans)
        {
            throw new LibraryException($"Ausleihlimit von {maxLoans} Medien erreicht.");
        }

        var today = this.dateProvider.Today;
        var loan = new Loan
        {
            MemberId = memberId,
            MediumId = mediumId,
            LoanDate = today,
            DueDate = today.AddDays(this.GetLoanPeriodInDays(medium.Type))
        };

        this.loanRepository.Add(loan);
        return loan;
    }

    /// <summary>
    /// Verlängert die aktive Ausleihe eines Mediums (A05). Nicht erlaubt bei Sperre (A07),
    /// bei überfälligen Medien oder wenn schon 2 Mal verlängert wurde.
    /// </summary>
    public Loan Extend(int mediumId)
    {
        var medium = this.GetMediumOrThrow(mediumId);
        var loan = this.loanRepository.GetActiveByMedium(mediumId)
                   ?? throw new LibraryException($"Das Medium «{medium.Title}» ist nicht ausgeliehen.");
        var member = this.GetMemberOrThrow(loan.MemberId);
        var today = this.dateProvider.Today;

        if (IsBlocked(member))
        {
            throw new LibraryException($"Verlängerung nicht möglich: offene Gebühren von CHF {member.OpenFees:0.00}.");
        }

        if (today > loan.DueDate)
        {
            throw new LibraryException("Überfällige Medien können nicht verlängert werden.");
        }

        if (loan.ExtensionCount >= MaxExtensions)
        {
            throw new LibraryException($"Das Medium wurde bereits {MaxExtensions} Mal verlängert.");
        }

        loan.DueDate = loan.DueDate.AddDays(this.GetLoanPeriodInDays(medium.Type));
        loan.ExtensionCount++;
        return loan;
    }

    /// <summary>
    /// Nimmt ein Medium zurück (A08): berechnet die Mahngebühr, belastet sie dem Mitglied
    /// und markiert die Ausleihe als zurückgegeben. Gibt die Gebühr zurück.
    /// </summary>
    public decimal Return(int mediumId)
    {
        var medium = this.GetMediumOrThrow(mediumId);
        var loan = this.loanRepository.GetActiveByMedium(mediumId)
                   ?? throw new LibraryException($"Das Medium «{medium.Title}» ist nicht ausgeliehen.");
        var member = this.GetMemberOrThrow(loan.MemberId);
        var today = this.dateProvider.Today;

        var fee = this.feeCalculator.CalculateFee(loan, member, medium.Type, today);

        member.OpenFees += fee;
        loan.ReturnDate = today;
        return fee;
    }

    /// <summary>
    /// True, wenn das Mitglied wegen offener Gebühren gesperrt ist (A07).
    /// </summary>
    private static bool IsBlocked(Member member)
    {
        return member.OpenFees >= FeeLimit;
    }

    /// <summary>
    /// Gibt das Mitglied zurück oder wirft eine KeyNotFoundException, wenn es nicht existiert.
    /// </summary>
    private Member GetMemberOrThrow(int memberId)
    {
        return this.memberRepository.GetById(memberId)
               ?? throw new KeyNotFoundException($"Mitglied {memberId} existiert nicht.");
    }

    /// <summary>
    /// Gibt das Medium zurück oder wirft eine KeyNotFoundException, wenn es nicht existiert.
    /// </summary>
    private Medium GetMediumOrThrow(int mediumId)
    {
        return this.mediumRepository.GetById(mediumId)
               ?? throw new KeyNotFoundException($"Medium {mediumId} existiert nicht.");
    }
}
