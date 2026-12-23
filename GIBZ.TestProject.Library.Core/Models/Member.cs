namespace GIBZ.TestProject.Library.Core.Models;

/// <summary>
/// Ein Mitglied der Bibliothek.
/// </summary>
public class Member
{
    /// <summary>Eindeutige Mitgliedsnummer.</summary>
    public int Id { get; set; }

    /// <summary>Vor- und Nachname.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Alter in Jahren.</summary>
    public int Age { get; set; }

    /// <summary>Noch nicht bezahlte Gebühren in CHF.</summary>
    public decimal OpenFees { get; set; }

    /// <summary>True, wenn das Mitglied unter 16 Jahre alt ist (Kind).</summary>
    public bool IsChild => this.Age < 16;
}
