namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Berechnet den Jahresbeitrag eines Mitglieds anhand des Alters (Anforderung A11).
/// </summary>
public class MembershipFeeCalculator
{
    /// <summary>
    /// Gibt den Jahresbeitrag in CHF für das angegebene Alter zurück.
    /// </summary>
    public decimal GetAnnualFee(int age)
    {
        if (age < 0 || age > 120)
        {
            throw new ArgumentOutOfRangeException(nameof(age));
        }

        if (age <= 15)
        {
            return 0.00m;
        }

        if (age <= 25)
        {
            return 20.00m;
        }

        if (age <= 64)
        {
            return 50.00m;
        }

        return 30.00m;
    }
}
