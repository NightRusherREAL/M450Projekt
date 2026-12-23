// Startpunkt der Webapplikation: registriert alle Dienste (Dependency Injection),
// lädt die Testdaten aus SeedData und startet den Webserver.
using GIBZ.TestProject.Library.Core.Data;
using GIBZ.TestProject.Library.Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Abhängigkeiten der Fachlogik (Dependency Injection)
var today = DateOnly.FromDateTime(DateTime.Today);
builder.Services.AddSingleton<IMemberRepository>(new InMemoryMemberRepository(SeedData.CreateMembers()));
builder.Services.AddSingleton<IMediumRepository>(new InMemoryMediumRepository(SeedData.CreateMedia()));
builder.Services.AddSingleton<ILoanRepository>(new InMemoryLoanRepository(SeedData.CreateLoans(today)));
builder.Services.AddSingleton<IFeeCalculator, FeeCalculator>();
builder.Services.AddSingleton<IDateProvider, SystemDateProvider>();
builder.Services.AddSingleton<LibraryService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
