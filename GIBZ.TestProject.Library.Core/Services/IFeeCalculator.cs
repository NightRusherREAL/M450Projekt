using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Berechnet die Mahngebühr für eine Ausleihe. Als Interface, damit man es in Tests durch einen Mock ersetzen kann.
/// </summary>
public interface IFeeCalculator
{
    /// <summary>Gibt die Mahngebühr in CHF zurück, wenn das Medium am returnDate zurückgegeben wird.</summary>
    decimal CalculateFee(Loan loan, Member member, MediumType mediumType, DateOnly returnDate);
}
