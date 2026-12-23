using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Berechnet die Mahngebühr, wenn ein Medium zu spät zurückgegeben wird (Anforderung A06).
/// </summary>
public class FeeCalculator : IFeeCalculator
{
    /// <summary>
    /// Berechnet die Gebühr: Tage zu spät mal Tagesansatz (DVD 1.00, sonst 0.50),
    /// Kinder bezahlen die Hälfte, höchstens CHF 20.00.
    /// </summary>
    public decimal CalculateFee(Loan loan, Member member, MediumType mediumType, DateOnly returnDate)
    {
        decimal fee = 0;
        var daysLate = returnDate.DayNumber - loan.DueDate.DayNumber + 1;

        if (daysLate > 0)
        {
            if (mediumType == MediumType.Dvd)
            {
                if (member.IsChild)
                {
                    fee = daysLate * 1.00m / 2;
                }
                else
                {
                    fee = daysLate * 1.00m;
                }
            }
            else
            {
                if (member.IsChild)
                {
                    fee = daysLate * 0.50m / 2;
                }
                else
                {
                    fee = daysLate * 0.50m;
                }
            }

            if (fee > 20.00m)
            {
                fee = 20.00m;
            }
        }

        return fee;
    }
}
