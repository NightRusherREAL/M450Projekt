namespace GIBZ.TestProject.Library.Core.Models;

public class Medium
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public MediumType Type { get; set; }
}
