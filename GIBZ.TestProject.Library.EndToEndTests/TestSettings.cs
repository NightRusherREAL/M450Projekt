namespace GIBZ.TestProject.Library.EndToEndTests;

/// <summary>
/// Die Webapplikation muss vor dem Ausführen der End-to-End-Tests separat gestartet werden
/// (Projekt GIBZ.TestProject.Library.Web, Profil "http").
/// </summary>
public static class TestSettings
{
    /// <summary>Adresse, unter der die gestartete Webapplikation läuft.</summary>
    public const string BaseUrl = "http://localhost:5080";

    /// <summary>
    /// Optionale Chrome-Version aus der Umgebungsvariable E2E_CHROME_VERSION.
    /// Leer (Normalfall) = das installierte Chrome wird verwendet.
    /// Auf Geräten mit firmenverwaltetem Chrome (öffnet beim Start die Profilauswahl) kann man z.B. "beta" setzen.
    /// Selenium Manager lädt dann automatisch "Chrome for Testing" herunter.
    /// </summary>
    public static readonly string? ChromeVersion = Environment.GetEnvironmentVariable("E2E_CHROME_VERSION");
}
