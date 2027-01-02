using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace GIBZ.TestProject.Library.EndToEndTests;

/// <summary>
/// End-to-End-Tests: Selenium steuert einen echten Chrome-Browser und testet ganze Benutzerabläufe
/// über die Weboberfläche. Voraussetzung: Die Webapplikation läuft unter TestSettings.BaseUrl.
/// Die Klasse ist IDisposable: xUnit ruft nach jedem Test Dispose() auf, dort wird aufgeräumt und der Browser geschlossen.
/// Die erwarteten Daten stammen aus SeedData und gelten relativ zum Startdatum. Die Webapplikation muss darum
/// am gleichen Tag gestartet worden sein, an dem die Tests laufen.
/// </summary>
public class LibraryWebTests : IDisposable
{
    private readonly IWebDriver driver;
    private readonly WebDriverWait wait;

    // Medien, die ein Test ausgeliehen hat. Dispose() gibt sie nach dem Test wieder zurück.
    private readonly List<int> mediaToReturn = new List<int>();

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
        // Während eine neue Seite lädt, kann ein gefundenes Element veralten. Dann wird einfach weiter gewartet.
        this.wait = new WebDriverWait(this.driver, TimeSpan.FromSeconds(5));
        this.wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    /// <summary>
    /// Wird nach jedem Test ausgeführt: gibt ausgeliehene Medien zurück und schliesst den Browser.
    /// </summary>
    public void Dispose()
    {
        try
        {
            // Aufräumen: Medien, die ein Test ausgeliehen hat, werden immer zurückgegeben, auch wenn der Test
            // vorher fehlgeschlagen ist. So bleibt der Zustand der Applikation gleich und die Reihenfolge der Tests spielt keine Rolle.
            // Ist das Medium schon zurückgegeben, zeigt die Seite nur die Meldung «nicht ausgeliehen».
            foreach (var mediumId in this.mediaToReturn)
            {
                this.ReturnMedium(mediumId);
            }
        }
        finally
        {
            // Den Browser immer schliessen, auch wenn das Aufräumen fehlschlägt.
            this.driver.Quit();
        }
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
        this.mediaToReturn.Add(103);
        var borrowMessage = this.WaitForMessage();

        // Assert 1
        Assert.StartsWith("«Heidi» wurde an Anna Meier ausgeliehen.", borrowMessage.Text);

        // Act 2: Medium 103 wieder zurückgeben
        this.driver.FindElement(By.XPath("//nav[@id='mainNav']/a[text()='Rückgabe']")).Click();
        this.wait.Until(d => d.Url.EndsWith("/Rueckgabe"));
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

    /// <summary>
    /// A08: Nach der Rückgabe ist das Medium wieder verfügbar. Geprüft wird das in der Mediensuche:
    /// Vor der Rückgabe steht beim Medium «Ausgeliehen», nach der Rückgabe «Verfügbar».
    /// </summary>
    [Fact]
    public void Return_BorrowedBook_MediumIsAvailableAgainInSearch()
    {
        // Arrange: Medium 106 ("Die unendliche Geschichte") an Mitglied 8 ("Hans Arnold") ausleihen
        this.BorrowMedium(8, 106);
        var statusBeforeReturn = this.GetStatusInSearch("unendliche", 106);

        // Act: Medium 106 zurückgeben
        this.ReturnMedium(106);
        var statusAfterReturn = this.GetStatusInSearch("unendliche", 106);

        // Assert
        Assert.Equal("Ausgeliehen", statusBeforeReturn);
        Assert.Equal("Verfügbar", statusAfterReturn);
    }

    /// <summary>
    /// A09: Bei einer unbekannten Mitgliedsnummer zeigt die Seite «Ausleihe» eine verständliche Fehlermeldung.
    /// Der Seitentitel zeigt, dass keine technische Fehlerseite angezeigt wird.
    /// </summary>
    [Fact]
    public void Borrow_UnknownMemberNumber_ShowsErrorMessage()
    {
        // Arrange
        // Testdaten: abnormal (Mitglied 999 gibt es nicht)
        this.OpenPage("/Ausleihe");
        this.EnterNumber("memberId", 999);
        this.EnterNumber("mediumId", 101);

        // Act
        this.driver.FindElement(By.XPath("//button[text()='Ausleihen']")).Click();
        var message = this.WaitForMessage();

        // Assert
        Assert.Equal("Mitglied 999 existiert nicht.", message.Text);
        Assert.Equal("Ausleihe - Bibliothek Musterstadt", this.driver.Title);
    }

    /// <summary>
    /// A09: Auch auf den Seiten «Verlängerung» und «Rückgabe» führt eine unbekannte Mediennummer
    /// zu einer verständlichen Fehlermeldung und nicht zu einer Fehlerseite.
    /// </summary>
    [Theory]
    [InlineData("/Verlaengerung", "Verlängern", "Verlängerung")]
    [InlineData("/Rueckgabe", "Zurückgeben", "Rückgabe")]
    public void ExtendOrReturn_UnknownMediumNumber_ShowsErrorMessage(string path, string buttonText, string pageTitle)
    {
        // Arrange
        // Testdaten: abnormal (Medium 999 gibt es nicht)
        this.OpenPage(path);
        this.EnterNumber("mediumId", 999);

        // Act
        this.driver.FindElement(By.XPath($"//form//button[text()='{buttonText}']")).Click();
        var message = this.WaitForMessage();

        // Assert
        Assert.Equal("Medium 999 existiert nicht.", message.Text);
        Assert.Equal($"{pageTitle} - Bibliothek Musterstadt", this.driver.Title);
    }

    /// <summary>
    /// A09: Das Mitgliederkonto zeigt bei einer unbekannten Mitgliedsnummer eine verständliche Fehlermeldung.
    /// </summary>
    [Fact]
    public void Account_UnknownMemberNumber_ShowsErrorMessage()
    {
        // Arrange
        // Testdaten: abnormal (Mitglied 999 gibt es nicht)
        this.OpenPage("/Konto");
        this.EnterNumber("memberId", 999);

        // Act
        this.driver.FindElement(By.XPath("//button[@id='accountButton']")).Click();
        var message = this.WaitForMessage();

        // Assert
        Assert.Equal("Mitglied 999 existiert nicht.", message.Text);
        Assert.Equal("Mitgliederkonto - Bibliothek Musterstadt", this.driver.Title);
    }

    /// <summary>
    /// A10: Das Konto von Anna Meier (Mitglied 1) zeigt Name, Kategorie, offene Gebühren und alle aktiven
    /// Ausleihen mit Rückgabefrist, Anzahl Verlängerungen und Tagen Verspätung.
    /// Die erwarteten Daten werden wie in SeedData.CreateLoans relativ zum heutigen Datum berechnet.
    /// </summary>
    [Fact]
    public void Account_MemberWithSeveralLoans_ShowsAllActiveLoans()
    {
        // Arrange
        // Laut SeedData: DVD 201 vor 7 Tagen ausgeliehen und heute fällig (noch nicht verspätet),
        // Buch 107 vor 60 Tagen ausgeliehen, 2 Mal verlängert und in 24 Tagen fällig.
        // Spalten: Nr. | Titel | Ausgeliehen am | Fällig am | Verlängerungen | Tage überfällig
        var today = DateOnly.FromDateTime(DateTime.Today);
        var expectedMemberData = new List<string> { "Mitglied: Anna Meier (Erwachsen)", "Offene Gebühren: CHF 0.00" };
        var expectedLoans = new List<string>
        {
            $"107 | Clean Code | {today.AddDays(-60):dd.MM.yyyy} | {today.AddDays(24):dd.MM.yyyy} | 2 | 0",
            $"201 | Die Schweizermacher | {today.AddDays(-7):dd.MM.yyyy} | {today:dd.MM.yyyy} | 0 | 0"
        };
        this.OpenPage("/Konto");
        this.EnterNumber("memberId", 1);

        // Act
        this.driver.FindElement(By.XPath("//button[@id='accountButton']")).Click();
        this.wait.Until(d => d.FindElement(By.XPath("//section[@id='account']")));
        var memberData = this.driver.FindElements(By.XPath("//section[@id='account']/p"))
            .Select(paragraph => paragraph.Text)
            .ToList();
        // Jede Zeile der Tabelle als Text "Zelle | Zelle | ...", sortiert nach Mediennummer
        var loans = this.driver.FindElements(By.XPath("//table[@id='loanTable']//tr[@class='loan']"))
            .Select(row => string.Join(" | ", row.FindElements(By.XPath("./td")).Select(cell => cell.Text)))
            .OrderBy(row => row)
            .ToList();

        // Assert
        Assert.Equal(expectedMemberData, memberData);
        Assert.Equal(expectedLoans, loans);
    }

    /// <summary>
    /// Smoketest: Jede Seite lässt sich über das Menü öffnen und zeigt ihren Titel (keine Fehlerseite).
    /// Schlägt dieser Test fehl, funktioniert die Applikation grundsätzlich nicht (Testabbruch, siehe Testkonzept Kapitel 11).
    /// </summary>
    [Theory]
    [InlineData("navSearch", "Mediensuche")]
    [InlineData("navBorrow", "Ausleihe")]
    [InlineData("navExtend", "Verlängerung")]
    [InlineData("navReturn", "Rückgabe")]
    [InlineData("navAccount", "Mitgliederkonto")]
    public void Navigation_MenuLinkClicked_OpensPageWithoutErrorPage(string linkId, string pageTitle)
    {
        // Arrange
        this.OpenPage("/");

        // Act
        this.driver.FindElement(By.XPath($"//nav[@id='mainNav']/a[@id='{linkId}']")).Click();
        this.wait.Until(d => d.FindElement(By.XPath("//main/h1")).Text == pageTitle);

        // Assert
        Assert.Equal($"{pageTitle} - Bibliothek Musterstadt", this.driver.Title);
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
    /// Leiht über die Seite «Ausleihe» ein Medium aus und merkt es für das Aufräumen in Dispose() vor.
    /// </summary>
    private void BorrowMedium(int memberId, int mediumId)
    {
        this.OpenPage("/Ausleihe");
        this.EnterNumber("memberId", memberId);
        this.EnterNumber("mediumId", mediumId);
        this.driver.FindElement(By.XPath("//button[text()='Ausleihen']")).Click();
        this.mediaToReturn.Add(mediumId);
        this.WaitForMessage();
    }

    /// <summary>
    /// Gibt über die Seite «Rückgabe» ein Medium zurück und wartet auf die Meldung.
    /// </summary>
    private void ReturnMedium(int mediumId)
    {
        this.OpenPage("/Rueckgabe");
        this.EnterNumber("mediumId", mediumId);
        this.driver.FindElement(By.XPath("//button[text()='Zurückgeben']")).Click();
        this.WaitForMessage();
    }

    /// <summary>
    /// Sucht in der Mediensuche nach dem Suchbegriff und gibt den Status des Mediums zurück ("Verfügbar" oder "Ausgeliehen").
    /// </summary>
    private string GetStatusInSearch(string searchTerm, int mediumId)
    {
        this.OpenPage("/");
        this.driver.FindElement(By.XPath("//input[@id='searchTerm']")).SendKeys(searchTerm);
        this.driver.FindElement(By.XPath("//button[@id='searchButton']")).Click();
        this.wait.Until(d => d.Url.Contains($"searchTerm={searchTerm}"));

        // Relativer XPath: die Tabellenzeile, deren erste Zelle die Mediennummer enthält, und darin die Zelle «status»
        var statusCell = this.wait.Until(d => d.FindElement(By.XPath($"//table[@id='resultTable']//tr[td[1]='{mediumId}']/td[@class='status']")));
        return statusCell.Text;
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
