using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Berechnet die Mahngebühr, wenn ein Medium zu spät zurückgegeben wird (Anforderung A06).
/// </summary>
public class FeeCalculator : IFeeCalculator
{
    private const decimal DailyFeeDvd = 1.00m;
    private const decimal DailyFeeBookAndMagazine = 0.50m;
    private const decimal MaxFeePerMedium = 20.00m;

    /// <summary>
    /// Berechnet die Gebühr: Tage zu spät mal Tagesansatz, höchstens CHF 20.00 pro Medium.
    /// Eine Rückgabe am Tag der Rückgabefrist oder früher kostet nichts.
    /// </summary>
    public decimal CalculateFee(Loan loan, Member member, MediumType mediumType, DateOnly returnDate)
    {
        var daysLate = returnDate.DayNumber - loan.DueDate.DayNumber;
        if (daysLate <= 0)
        {
            return 0m;
        }

        var fee = daysLate * GetDailyFee(mediumType, member);
        return Math.Min(fee, MaxFeePerMedium);
    }

    /// <summary>
    /// Gibt den Tagesansatz zurück: DVD CHF 1.00, Buch und Zeitschrift CHF 0.50. Kinder bezahlen die Hälfte.
    /// </summary>
    private static decimal GetDailyFee(MediumType mediumType, Member member)
    {
        var dailyFee = mediumType == MediumType.Dvd ? DailyFeeDvd : DailyFeeBookAndMagazine;
        if (member.IsChild)
        {
            dailyFee = dailyFee / 2;
        }

        return dailyFee;
    }
}
