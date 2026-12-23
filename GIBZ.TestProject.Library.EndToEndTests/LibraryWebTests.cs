using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace GIBZ.TestProject.Library.EndToEndTests;

/// <summary>
/// End-to-End-Tests: Selenium steuert einen echten Chrome-Browser und testet ganze Benutzerabläufe
/// über die Weboberfläche. Voraussetzung: Die Webapplikation läuft unter TestSettings.BaseUrl.
/// Die Klasse ist IDisposable: xUnit ruft nach jedem Test Dispose() auf, dort wird der Browser geschlossen.
/// </summary>
public class LibraryWebTests : IDisposable
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    /// <summary>
    /// Wird vor jedem Test ausgeführt: startet Chrome und richtet die Warte-Strategie ein.
    /// </summary>
    public LibraryWebTests()
    {
        var options = new ChromeOptions();
        // Browser ohne Fenster starten. Diese Zeile auskommentieren, um dem Test zuzuschauen.
        options.AddArgument("--headless=new");

        // Nur wenn E2E_CHROME_VERSION gesetzt ist: diese Chrome-Version verwenden (siehe TestSettings).
        if (!string.IsNullOrEmpty(TestSettings.ChromeVersion))
        {
            options.BrowserVersion = TestSettings.ChromeVersion;
        }

        // Selenium Manager lädt den passenden ChromeDriver automatisch herunter.
        this.driver = new ChromeDriver(options);

        // Explizite Warte-Strategie: höchstens 5 Sekunden warten, bis eine Bedingung erfüllt ist.
        this.wait = new WebDriverWait(this.driver, TimeSpan.FromSeconds(5));
    }

    /// <summary>
    /// Wird nach jedem Test ausgeführt: schliesst den Browser.
    /// </summary>
    public void Dispose()
    {
        this.driver.Quit();
    }

    /// <summary>
    /// A01: Ein Benutzer sucht klein geschrieben nach "heidi" und sieht beide Treffer, sortiert nach Titel.
    /// </summary>
    [Fact]
    public void Search_TitleInLowerCase_ShowsMatchingMediaSortedByTitle()
    {
        // Arrange
        this.OpenPage("/");

        // Act
        this.driver.FindElement(By.XPath("//input[@id='searchTerm']")).SendKeys("heidi");
        this.driver.FindElement(By.XPath("//button[@id='searchButton']")).Click();
        this.wait.Until(d => d.Url.Contains("searchTerm=heidi"));

        // Assert
        var titles = this.driver.FindElements(By.XPath("//table[@id='resultTable']//td[@class='title']"))
            .Select(cell => cell.Text)
            .ToList();
        Assert.Equal(new List<string> { "Heidi", "Heidi (Film)" }, titles);
    }

    /// <summary>
    /// A02 und A08: Ein Mitglied leiht ein Buch aus und gibt es danach wieder zurück.
    /// Am Ende ist der Zustand der Applikation wieder gleich wie vorher.
    /// </summary>
    [Fact]
    public void BorrowAndReturn_AvailableBook_ShowsSuccessMessages()
    {
        // Arrange
        this.OpenPage("/Ausleihe");

        // Act 1: Medium 103 ("Heidi") an Mitglied 1 ("Anna Meier") ausleihen
        this.EnterNumber("memberId", 1);
        this.EnterNumber("mediumId", 103);
        this.driver.FindElement(By.XPath("//button[text()='Ausleihen']")).Click();
        var borrowMessage = this.WaitForMessage();

        // Assert 1
        Assert.StartsWith("«Heidi» wurde an Anna Meier ausgeliehen.", borrowMessage.Text);

        // Act 2: Medium 103 wieder zurückgeben
        this.driver.FindElement(By.XPath("//nav[@id='mainNav']/a[text()='Rückgabe']")).Click();
        this.EnterNumber("mediumId", 103);
        this.driver.FindElement(By.XPath("//button[text()='Zurückgeben']")).Click();
        var returnMessage = this.WaitForMessage();

        // Assert 2
        Assert.Equal("Medium zurückgenommen. Keine Mahngebühr.", returnMessage.Text);
    }

    /// <summary>
    /// A09: Bei einer unbekannten Mediennummer erscheint eine verständliche Fehlermeldung (keine Fehlerseite).
    /// </summary>
    [Fact]
    public void Borrow_UnknownMediumNumber_ShowsErrorMessage()
    {
        // Arrange
        this.OpenPage("/Ausleihe");
        this.EnterNumber("memberId", 1);
        this.EnterNumber("mediumId", 999);

        // Act
        this.driver.FindElement(By.XPath("//button[text()='Ausleihen']")).Click();
        var message = this.WaitForMessage();

        // Assert
        Assert.Equal("Medium 999 existiert nicht.", message.Text);
    }

    /// <summary>
    /// A10: Das Mitgliederkonto von Peter Odermatt zeigt Name, Kategorie, offene Gebühren
    /// und die überfällige Ausleihe mit den Tagen Verspätung (laut SeedData 5 Tage).
    /// </summary>
    [Fact]
    public void Account_MemberWithOverdueBook_ShowsAccountData()
    {
        // Arrange
        this.OpenPage("/Konto");
        this.EnterNumber("memberId", 3);

        // Act
        this.driver.FindElement(By.XPath("//button[@id='accountButton']")).Click();
        this.wait.Until(d => d.FindElement(By.XPath("//section[@id='account']")));

        // Assert
        Assert.Equal("Peter Odermatt", this.driver.FindElement(By.XPath("//span[@id='memberName']")).Text);
        Assert.Equal("Erwachsen", this.driver.FindElement(By.XPath("//span[@id='memberCategory']")).Text);
        Assert.Equal("12.50", this.driver.FindElement(By.XPath("//span[@id='openFees']")).Text);
        Assert.Equal("5", this.driver.FindElement(By.XPath("//tr[@class='loan']/td[@class='daysOverdue']")).Text);
    }

    // ---------------------------------------------------------------
    // Hilfsmethoden
    // ---------------------------------------------------------------

    /// <summary>Öffnet eine Seite der Webapplikation, z.B. "/Ausleihe".</summary>
    private void OpenPage(string path)
    {
        this.driver.Navigate().GoToUrl(TestSettings.BaseUrl + path);
    }

    /// <summary>Schreibt eine Zahl in das Eingabefeld mit der angegebenen id.</summary>
    private void EnterNumber(string inputId, int value)
    {
        var input = this.driver.FindElement(By.XPath($"//input[@id='{inputId}']"));
        input.Clear();
        input.SendKeys(value.ToString());
    }

    /// <summary>
    /// Wartet (höchstens 5 Sekunden), bis die Erfolgs- oder Fehlermeldung angezeigt wird, und gibt sie zurück.
    /// Erscheint keine Meldung, schlägt der Test mit einer WebDriverTimeoutException fehl.
    /// </summary>
    private IWebElement WaitForMessage()
    {
        // Diese Meldung erscheint im Testresultat, falls die Zeit abläuft.
        this.wait.Message = "Es wurde keine Meldung angezeigt (evtl. Fehlerseite statt Fehlermeldung).";
        return this.wait.Until(d => d.FindElement(By.XPath("//div[@id='message']")));
    }
}
