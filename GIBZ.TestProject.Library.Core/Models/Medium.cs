namespace GIBZ.TestProject.Library.Core.Models;

/// <summary>
/// Ein Medium der Bibliothek (Buch, DVD oder Zeitschrift).
/// </summary>
public class Medium
{
    /// <summary>Eindeutige Mediennummer.</summary>
    public int Id { get; set; }

    /// <summary>Titel des Mediums.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Autor bzw. Regisseur des Mediums.</summary>
    public string Author { get; set; } = string.Empty;

    /// <summary>Art des Mediums (Buch, DVD, Zeitschrift).</summary>
    public MediumType Type { get; set; }
}
