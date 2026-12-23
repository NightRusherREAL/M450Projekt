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

    /// <summary>
    /// A11: Mitglieder von 16 bis 25 Jahren bezahlen CHF 20.00.
    /// </summary>
    [Theory]
    [InlineData(16)]  // Testdaten: Grenzwert (erstes Jahr mit Beitrag)
    [InlineData(20)]  // Testdaten: normal
    [InlineData(25)]  // Testdaten: Grenzwert (letztes Jahr mit CHF 20.00)
    public void GetAnnualFee_AgeSixteenToTwentyFive_ReturnsTwenty(int age)
    {
        // Arrange
        var calculator = new MembershipFeeCalculator();

        // Act
        var fee = calculator.GetAnnualFee(age);

        // Assert
        Assert.Equal(20.00m, fee);
    }

    /// <summary>
    /// A11: Mitglieder von 26 bis 64 Jahren bezahlen CHF 50.00.
    /// </summary>
    [Theory]
    [InlineData(26)]  // Testdaten: Grenzwert (erstes Jahr mit CHF 50.00)
    [InlineData(40)]  // Testdaten: normal
    [InlineData(64)]  // Testdaten: Grenzwert (letztes Jahr mit CHF 50.00)
    public void GetAnnualFee_AgeTwentySixToSixtyFour_ReturnsFifty(int age)
    {
        // Arrange
        var calculator = new MembershipFeeCalculator();

        // Act
        var fee = calculator.GetAnnualFee(age);

        // Assert
        Assert.Equal(50.00m, fee);
    }

    /// <summary>
    /// A11: Mitglieder ab 65 Jahren bezahlen CHF 30.00.
    /// </summary>
    [Theory]
    [InlineData(65)]   // Testdaten: Grenzwert (erstes Jahr mit CHF 30.00)
    [InlineData(80)]   // Testdaten: normal
    [InlineData(120)]  // Testdaten: Grenzwert und extrem (höchstes erlaubtes Alter)
    public void GetAnnualFee_AgeSixtyFiveOrOlder_ReturnsThirty(int age)
    {
        // Arrange
        var calculator = new MembershipFeeCalculator();

        // Act
        var fee = calculator.GetAnnualFee(age);

        // Assert
        Assert.Equal(30.00m, fee);
    }

    /// <summary>
    /// A11: Ein Alter unter 0 oder über 120 führt zu einer ArgumentOutOfRangeException.
    /// </summary>
    [Theory]
    [InlineData(-1)]            // Testdaten: Grenzwert und abnormal (knapp unter 0)
    [InlineData(121)]           // Testdaten: Grenzwert und abnormal (knapp über 120)
    [InlineData(int.MinValue)]  // Testdaten: extrem und abnormal (kleinste mögliche Zahl)
    [InlineData(int.MaxValue)]  // Testdaten: extrem und abnormal (grösste mögliche Zahl)
    public void GetAnnualFee_AgeOutOfRange_ThrowsArgumentOutOfRangeException(int age)
    {
        // Arrange
        var calculator = new MembershipFeeCalculator();

        // Act
        Action action = () => calculator.GetAnnualFee(age);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(action);
    }
}
