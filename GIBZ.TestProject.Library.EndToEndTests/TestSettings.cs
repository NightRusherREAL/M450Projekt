namespace GIBZ.TestProject.Library.EndToEndTests;

/// <summary>
/// Die Webapplikation muss vor dem Ausführen der End-to-End-Tests separat gestartet werden
/// (Projekt GIBZ.TestProject.Library.Web, Profil "http").
/// </summary>
public static class TestSettings
{
    public const string BaseUrl = "http://localhost:5080";
}
