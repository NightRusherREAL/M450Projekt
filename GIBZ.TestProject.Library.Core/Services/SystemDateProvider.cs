namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Echte Implementierung von IDateProvider: liefert das aktuelle Datum des Computers.
/// </summary>
public class SystemDateProvider : IDateProvider
{
    /// <summary>Das heutige Datum laut Systemuhr.</summary>
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
}
