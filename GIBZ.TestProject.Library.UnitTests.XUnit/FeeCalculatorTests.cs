using GIBZ.TestProject.Library.Core.Models;
using GIBZ.TestProject.Library.Core.Services;

namespace GIBZ.TestProject.Library.UnitTests.XUnit;

/// <summary>
/// Unit Tests für den FeeCalculator (Anforderung A06 Mahngebühren).
/// Der FeeCalculator hat keine Abhängigkeiten, darum braucht es hier keine Mocks.
/// Benennung der Tests: Methode_Situation_ErwartetesResultat
/// </summary>
public class FeeCalculatorTests
{
    // Alter für ein erwachsenes Mitglied und für ein Kind (unter 16).
    private const int AdultAge = 30;
    private const int ChildAge = 10;

    // Fixe Rückgabefrist für alle Tests, damit die Tests nicht vom heutigen Datum abhängen.
    private static readonly DateOnly DueDate = new DateOnly(2027, 1, 20);

    // Das Objekt, das wir testen. xUnit erstellt für jeden Test eine neue Instanz der Testklasse.
    private readonly FeeCalculator feeCalculator = new FeeCalculator();

    /// <summary>
    /// A06: Eine Rückgabe am Tag der Rückgabefrist ist nicht verspätet und kostet nichts.
    /// </summary>
    [Fact]
    public void CalculateFee_ReturnedOnDueDate_ReturnsZero()
    {
        // Arrange
        // Testdaten: Grenzwert (Rückgabe genau am letzten erlaubten Tag)
        var loan = new Loan { DueDate = DueDate };
        var member = new Member { Age = AdultAge };

        // Act
        var fee = this.feeCalculator.CalculateFee(loan, member, MediumType.Book, DueDate);

        // Assert
        Assert.Equal(0m, fee);
    }

    /// <summary>
    /// A06: Eine Rückgabe vor der Rückgabefrist kostet nichts.
    /// </summary>
    [Fact]
    public void CalculateFee_ReturnedBeforeDueDate_ReturnsZero()
    {
        // Arrange
        // Testdaten: normal (5 Tage zu früh zurückgegeben)
        var loan = new Loan { DueDate = DueDate };
        var member = new Member { Age = AdultAge };
        var returnDate = DueDate.AddDays(-5);

        // Act
        var fee = this.feeCalculator.CalculateFee(loan, member, MediumType.Book, returnDate);

        // Assert
        Assert.Equal(0m, fee);
    }

    /// <summary>
    /// A06: Erwachsene bezahlen pro Tag Verspätung CHF 0.50 (Buch, Zeitschrift) bzw. CHF 1.00 (DVD).
    /// Hinweis: In Attributen sind keine decimal-Werte erlaubt, darum wird double verwendet und umgewandelt.
    /// </summary>
    [Theory]
    [InlineData(MediumType.Book, 1, 0.50)]      // Testdaten: Grenzwert (erster verspäteter Tag)
    [InlineData(MediumType.Book, 4, 2.00)]      // Testdaten: normal
    [InlineData(MediumType.Magazine, 4, 2.00)]  // Testdaten: normal
    [InlineData(MediumType.Dvd, 3, 3.00)]       // Testdaten: normal
    [InlineData(MediumType.Book, 39, 19.50)]    // Testdaten: Grenzwert (knapp unter dem Maximum)
    public void CalculateFee_AdultReturnsLate_ReturnsDailyRateTimesDaysLate(MediumType mediumType, int daysLate, double expectedFee)
    {
        // Arrange
        var loan = new Loan { DueDate = DueDate };
        var member = new Member { Age = AdultAge };
        var returnDate = DueDate.AddDays(daysLate);

        // Act
        var fee = this.feeCalculator.CalculateFee(loan, member, mediumType, returnDate);

        // Assert
        Assert.Equal((decimal)expectedFee, fee);
    }

    /// <summary>
    /// A06: Kinder bezahlen die Hälfte.
    /// </summary>
    [Theory]
    [InlineData(MediumType.Book, 4, 1.00)]      // Testdaten: normal
    [InlineData(MediumType.Magazine, 2, 0.50)]  // Testdaten: normal
    [InlineData(MediumType.Dvd, 3, 1.50)]       // Testdaten: normal
    public void CalculateFee_ChildReturnsLate_PaysHalf(MediumType mediumType, int daysLate, double expectedFee)
    {
        // Arrange
        var loan = new Loan { DueDate = DueDate };
        var member = new Member { Age = ChildAge };
        var returnDate = DueDate.AddDays(daysLate);

        // Act
        var fee = this.feeCalculator.CalculateFee(loan, member, mediumType, returnDate);

        // Assert
        Assert.Equal((decimal)expectedFee, fee);
    }

    /// <summary>
    /// A06: Die Gebühr beträgt höchstens CHF 20.00 pro Medium.
    /// </summary>
    [Theory]
    [InlineData(AdultAge, MediumType.Book, 40)]    // Testdaten: Grenzwert (ergibt genau 20.00)
    [InlineData(AdultAge, MediumType.Book, 41)]    // Testdaten: Grenzwert (ergibt knapp über 20.00)
    [InlineData(AdultAge, MediumType.Dvd, 1000)]   // Testdaten: extrem (sehr viele Tage)
    [InlineData(ChildAge, MediumType.Dvd, 40)]     // Testdaten: Grenzwert (Kind, ergibt genau 20.00)
    public void CalculateFee_FeeWouldBeAboveMaximum_ReturnsMaximum(int age, MediumType mediumType, int daysLate)
    {
        // Arrange
        var loan = new Loan { DueDate = DueDate };
        var member = new Member { Age = age };
        var returnDate = DueDate.AddDays(daysLate);

        // Act
        var fee = this.feeCalculator.CalculateFee(loan, member, mediumType, returnDate);

        // Assert
        Assert.Equal(20.00m, fee);
    }

    /// <summary>
    /// A06: Auch beim grösstmöglichen Datum wird höchstens CHF 20.00 verlangt.
    /// </summary>
    [Fact]
    public void CalculateFee_ReturnedOnLargestPossibleDate_ReturnsMaximum()
    {
        // Arrange
        // Testdaten: extrem (31.12.9999, das grösste Datum, das DateOnly kennt)
        var loan = new Loan { DueDate = DueDate };
        var member = new Member { Age = AdultAge };

        // Act
        var fee = this.feeCalculator.CalculateFee(loan, member, MediumType.Dvd, DateOnly.MaxValue);

        // Assert
        Assert.Equal(20.00m, fee);
    }

    /// <summary>
    /// A06: Ein unsinniges Rückgabedatum (vor der Ausleihe) darf keine Gebühr auslösen.
    /// </summary>
    [Fact]
    public void CalculateFee_ReturnDateBeforeLoanDate_ReturnsZero()
    {
        // Arrange
        // Testdaten: abnormal (Rückgabe im Jahr 0001, das kann es in der Realität nicht geben)
        var loan = new Loan { LoanDate = DueDate.AddDays(-28), DueDate = DueDate };
        var member = new Member { Age = AdultAge };

        // Act
        var fee = this.feeCalculator.CalculateFee(loan, member, MediumType.Book, DateOnly.MinValue);

        // Assert
        Assert.Equal(0m, fee);
    }
}
