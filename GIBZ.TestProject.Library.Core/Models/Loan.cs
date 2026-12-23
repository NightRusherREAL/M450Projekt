namespace GIBZ.TestProject.Library.Core.Models;

/// <summary>
/// Eine Ausleihe: Welches Mitglied hat welches Medium wann ausgeliehen und bis wann muss es zurück sein.
/// </summary>
public class Loan
{
    /// <summary>Eindeutige Nummer der Ausleihe.</summary>
    public int Id { get; set; }

    /// <summary>Nummer des Mitglieds, das ausgeliehen hat.</summary>
    public int MemberId { get; set; }

    /// <summary>Nummer des ausgeliehenen Mediums.</summary>
    public int MediumId { get; set; }

    /// <summary>Datum, an dem ausgeliehen wurde.</summary>
    public DateOnly LoanDate { get; set; }

    /// <summary>Rückgabefrist (letzter Tag, an dem man ohne Gebühr zurückgeben kann).</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Wie oft die Ausleihe schon verlängert wurde.</summary>
    public int ExtensionCount { get; set; }

    /// <summary>Datum der Rückgabe. Null, solange das Medium noch nicht zurückgegeben wurde.</summary>
    public DateOnly? ReturnDate { get; set; }

    /// <summary>True, solange das Medium noch nicht zurückgegeben wurde.</summary>
    public bool IsActive => this.ReturnDate == null;
}
