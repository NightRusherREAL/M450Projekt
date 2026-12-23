namespace GIBZ.TestProject.Library.Core.Models;

public class Member
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public decimal OpenFees { get; set; }

    public bool IsChild => this.Age < 16;
}
