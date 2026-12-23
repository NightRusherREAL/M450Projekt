using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

public interface IMediumRepository
{
    Medium? GetById(int id);

    IReadOnlyList<Medium> GetAll();
}
