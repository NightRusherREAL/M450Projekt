using GIBZ.TestProject.Library.Core.Services;

namespace GIBZ.TestProject.Library.UnitTests.XUnit;

/// <summary>
/// Unit Tests für den MembershipFeeCalculator (Anforderung A11 Jahresbeitrag).
/// Diese Tests wurden per TDD geschrieben: zuerst der Test (rot), dann der Code (grün), dann aufräumen (refactor).
/// </summary>
public class MembershipFeeCalculatorTests
{
    /// <summary>
    /// A11: Kinder von 0 bis 15 Jahren bezahlen nichts.
    /// </summary>
    [Theory]
    [InlineData(0)]   // Testdaten: Grenzwert (jüngstes erlaubtes Alter)
    [InlineData(10)]  // Testdaten: normal
    [InlineData(15)]  // Testdaten: Grenzwert (letztes Jahr gratis)
    public void GetAnnualFee_AgeZeroToFifteen_ReturnsZero(int age)
    {
        // Arrange
        var calculator = new MembershipFeeCalculator();

        // Act
        var fee = calculator.GetAnnualFee(age);

        // Assert
        Assert.Equal(0.00m, fee);
    }
}
