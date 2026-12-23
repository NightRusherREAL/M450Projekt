using GIBZ.TestProject.Library.Core.Services;

namespace GIBZ.TestProject.Library.AcceptanceTests.Support;

/// <summary>
/// Stub für IDateProvider: liefert immer das gleiche Datum.
/// So hängen die Szenarien nicht vom echten heutigen Datum ab.
/// </summary>
public class FixedDateProvider : IDateProvider
{
    /// <summary>Speichert das Datum, das als "heute" gelten soll.</summary>
    public FixedDateProvider(DateOnly today)
    {
        this.Today = today;
    }

    /// <summary>Das fixe "heutige" Datum.</summary>
    public DateOnly Today { get; }
}
