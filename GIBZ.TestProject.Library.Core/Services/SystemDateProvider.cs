namespace GIBZ.TestProject.Library.Core.Services;

public class SystemDateProvider : IDateProvider
{
    public DateOnly Today => DateOnly.FromDateTime(DateTime.Today);
}
