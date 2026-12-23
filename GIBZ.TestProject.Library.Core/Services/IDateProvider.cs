namespace GIBZ.TestProject.Library.Core.Services;

/// <summary>
/// Liefert das heutige Datum. Als Interface, damit Tests ein fixes Datum verwenden können.
/// </summary>
public interface IDateProvider
{
    /// <summary>Das heutige Datum.</summary>
    DateOnly Today { get; }
}
