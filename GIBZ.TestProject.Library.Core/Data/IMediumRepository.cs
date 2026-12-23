using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

/// <summary>
/// Zugriff auf die gespeicherten Medien.
/// </summary>
public interface IMediumRepository
{
    /// <summary>Das Medium mit dieser Nummer oder null, wenn es nicht existiert.</summary>
    Medium? GetById(int id);

    /// <summary>Alle Medien der Bibliothek.</summary>
    IReadOnlyList<Medium> GetAll();
}
