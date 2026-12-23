using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

public interface IMemberRepository
{
    Member? GetById(int id);
}
