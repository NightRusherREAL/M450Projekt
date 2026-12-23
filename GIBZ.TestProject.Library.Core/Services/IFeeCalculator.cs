using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Services;

public interface IFeeCalculator
{
    decimal CalculateFee(Loan loan, Member member, MediumType mediumType, DateOnly returnDate);
}
