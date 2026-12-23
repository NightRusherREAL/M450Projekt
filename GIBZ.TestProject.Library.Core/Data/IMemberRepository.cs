using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

/// <summary>
/// Zugriff auf die gespeicherten Mitglieder.
/// </summary>
public interface IMemberRepository
{
    /// <summary>Das Mitglied mit dieser Nummer oder null, wenn es nicht existiert.</summary>
    Member? GetById(int id);
}
