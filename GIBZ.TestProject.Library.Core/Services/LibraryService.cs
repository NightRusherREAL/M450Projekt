using GIBZ.TestProject.Library.Core.Data;
using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Services;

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

    public IReadOnlyList<Medium> Search(string? searchTerm)
    {
        var media = this.mediumRepository.GetAll();

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return media.OrderBy(m => m.Title).ToList();
        }

        return media
            .Where(m => m.Title.Contains(searchTerm) || m.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Title)
            .ToList();
    }

    public bool IsAvailable(int mediumId)
    {
        return this.loanRepository.GetActiveByMedium(mediumId) == null;
    }

    public Member? FindMember(int memberId)
    {
        return this.memberRepository.GetById(memberId);
    }

    public Medium? FindMedium(int mediumId)
    {
        return this.mediumRepository.GetById(mediumId);
    }

    public IReadOnlyList<Loan> GetActiveLoans(int memberId)
    {
        return this.loanRepository.GetActiveByMember(memberId);
    }

    public int GetLoanPeriodInDays(MediumType mediumType)
    {
        return mediumType switch
        {
            MediumType.Book => 28,
            MediumType.Dvd => 14,
            MediumType.Magazine => 14,
            _ => throw new ArgumentOutOfRangeException(nameof(mediumType))
        };
    }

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

        if (activeLoans.Count > maxLoans)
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

        loan.DueDate = today.AddDays(this.GetLoanPeriodInDays(medium.Type));
        loan.ExtensionCount++;
        return loan;
    }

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

    private static bool IsBlocked(Member member)
    {
        return member.OpenFees > FeeLimit;
    }

    private Member GetMemberOrThrow(int memberId)
    {
        return this.memberRepository.GetById(memberId)
               ?? throw new KeyNotFoundException($"Mitglied {memberId} existiert nicht.");
    }

    private Medium GetMediumOrThrow(int mediumId)
    {
        return this.mediumRepository.GetById(mediumId)
               ?? throw new KeyNotFoundException($"Medium {mediumId} existiert nicht.");
    }
}
