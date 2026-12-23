namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Wird geworfen, wenn eine Geschäftsregel der Bibliothek verletzt wird
/// (z.B. Medium bereits ausgeliehen, Ausleihlimit erreicht, Mitglied gesperrt).
/// </summary>
public class LibraryException : Exception
{
    public LibraryException(string message) : base(message)
    {
    }
}
