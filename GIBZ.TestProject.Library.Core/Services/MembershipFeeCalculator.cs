namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Berechnet den Jahresbeitrag eines Mitglieds anhand des Alters (Anforderung A11).
/// Wurde testgetrieben (TDD) entwickelt, siehe MembershipFeeCalculatorTests.
/// </summary>
public class MembershipFeeCalculator
{
    // Erlaubter Altersbereich
    private const int MinAge = 0;
    private const int MaxAge = 120;

    // Höchstalter der einzelnen Altersgruppen
    private const int MaxAgeChild = 15;
    private const int MaxAgeYoungAdult = 25;
    private const int MaxAgeAdult = 64;

    // Jahresbeitrag pro Altersgruppe in CHF
    private const decimal FeeChild = 0.00m;
    private const decimal FeeYoungAdult = 20.00m;
    private const decimal FeeAdult = 50.00m;
    private const decimal FeeSenior = 30.00m;

    /// <summary>
    /// Gibt den Jahresbeitrag in CHF zurück: 0–15 Jahre gratis, 16–25 Jahre CHF 20.00,
    /// 26–64 Jahre CHF 50.00, ab 65 Jahren CHF 30.00.
    /// Wirft eine ArgumentOutOfRangeException, wenn das Alter unter 0 oder über 120 ist.
    /// </summary>
    public decimal GetAnnualFee(int age)
    {
        if (age < MinAge || age > MaxAge)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Das Alter muss zwischen 0 und 120 Jahren liegen.");
        }

        if (age <= MaxAgeChild)
        {
            return FeeChild;
        }

        if (age <= MaxAgeYoungAdult)
        {
            return FeeYoungAdult;
        }

        if (age <= MaxAgeAdult)
        {
            return FeeAdult;
        }

        return FeeSenior;
    }
}
