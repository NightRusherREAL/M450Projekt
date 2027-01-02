using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.UnitTests.XUnit;

/// <summary>
/// Unit Tests für das Model Loan (Anforderung A08 Rückgabe).
/// Die Repositories erkennen an IsActive, ob ein Medium noch ausgeliehen ist.
/// Ergänzt nach dem Mutation Testing: Stryker hat gezeigt, dass IsActive von keinem Unit Test ausgeführt wurde.
/// Benennung der Tests: Methode_Situation_ErwartetesResultat
/// </summary>
public class LoanTests
{
    // Fixes Datum, damit die Tests nicht vom heutigen Datum abhängen.
    private static readonly DateOnly DueDate = new DateOnly(2027, 1, 20);

    /// <summary>
    /// A08: Solange kein Rückgabedatum gesetzt ist, ist die Ausleihe aktiv (das Medium ist ausgeliehen).
    /// </summary>
    [Fact]
    public void IsActive_NoReturnDate_ReturnsTrue()
    {
        // Arrange
        // Testdaten: normal (Medium ist noch nicht zurückgegeben)
        var loan = new Loan { DueDate = DueDate };

        // Act
        var isActive = loan.IsActive;

        // Assert
        Assert.True(isActive);
    }

    /// <summary>
    /// A08: Nach der Rückgabe (Rückgabedatum gesetzt) ist die Ausleihe nicht mehr aktiv, das Medium ist wieder verfügbar.
    /// </summary>
    [Fact]
    public void IsActive_ReturnDateSet_ReturnsFalse()
    {
        // Arrange
        // Testdaten: Grenzwert (Rückgabe genau am Tag der Rückgabefrist)
        var loan = new Loan { DueDate = DueDate, ReturnDate = DueDate };

        // Act
        var isActive = loan.IsActive;

        // Assert
        Assert.False(isActive);
    }
}
