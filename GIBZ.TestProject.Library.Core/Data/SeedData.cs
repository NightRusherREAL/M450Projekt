using GIBZ.TestProject.Library.Core.Models;

namespace GIBZ.TestProject.Library.Core.Data;

/// <summary>
/// Fixe Testdaten der Bibliothek. Ausleihen werden relativ zum übergebenen Datum erstellt.
/// </summary>
public static class SeedData
{
    /// <summary>Erstellt die 8 Testmitglieder (Kinder, Erwachsene, Mitglieder mit offenen Gebühren).</summary>
    public static List<Member> CreateMembers()
    {
        return new List<Member>
        {
            new() { Id = 1, Name = "Anna Meier",        Age = 34, OpenFees = 0.00m },
            new() { Id = 2, Name = "Luca Meier",        Age = 10, OpenFees = 0.00m },
            new() { Id = 3, Name = "Peter Odermatt",    Age = 70, OpenFees = 12.50m },
            new() { Id = 4, Name = "Sara Iten",         Age = 17, OpenFees = 10.00m },
            new() { Id = 5, Name = "Marco Baumgartner", Age = 45, OpenFees = 0.00m },
            new() { Id = 6, Name = "Nina Hess",         Age = 12, OpenFees = 0.00m },
            new() { Id = 7, Name = "Lea Zimmermann",    Age = 15, OpenFees = 2.00m },
            new() { Id = 8, Name = "Hans Arnold",       Age = 81, OpenFees = 0.00m }
        };
    }

    /// <summary>Erstellt die Testmedien (Bücher 1xx, DVDs 2xx, Zeitschriften 3xx).</summary>
    public static List<Medium> CreateMedia()
    {
        return new List<Medium>
        {
            new() { Id = 101, Type = MediumType.Book,     Title = "Die Physiker",                    Author = "Friedrich Dürrenmatt" },
            new() { Id = 102, Type = MediumType.Book,     Title = "Der Richter und sein Henker",     Author = "Friedrich Dürrenmatt" },
            new() { Id = 103, Type = MediumType.Book,     Title = "Heidi",                           Author = "Johanna Spyri" },
            new() { Id = 104, Type = MediumType.Book,     Title = "Wilhelm Tell",                    Author = "Friedrich Schiller" },
            new() { Id = 105, Type = MediumType.Book,     Title = "Momo",                            Author = "Michael Ende" },
            new() { Id = 106, Type = MediumType.Book,     Title = "Die unendliche Geschichte",       Author = "Michael Ende" },
            new() { Id = 107, Type = MediumType.Book,     Title = "Clean Code",                      Author = "Robert C. Martin" },
            new() { Id = 108, Type = MediumType.Book,     Title = "Der Besuch der alten Dame",       Author = "Friedrich Dürrenmatt" },
            new() { Id = 109, Type = MediumType.Book,     Title = "Homo Faber",                      Author = "Max Frisch" },
            new() { Id = 110, Type = MediumType.Book,     Title = "Andorra",                         Author = "Max Frisch" },
            new() { Id = 201, Type = MediumType.Dvd,      Title = "Die Schweizermacher",             Author = "Rolf Lyssy" },
            new() { Id = 202, Type = MediumType.Dvd,      Title = "Mein Name ist Eugen",             Author = "Michael Steiner" },
            new() { Id = 203, Type = MediumType.Dvd,      Title = "Heidi (Film)",                    Author = "Alain Gsponer" },
            new() { Id = 301, Type = MediumType.Magazine, Title = "Natur und Technik 12/2026",       Author = "Redaktion" },
            new() { Id = 302, Type = MediumType.Magazine, Title = "Bergwelt 11/2026",                Author = "Redaktion" }
        };
    }

    /// <summary>Erstellt die Testausleihen. Alle Daten werden relativ zu «today» berechnet.</summary>
    public static List<Loan> CreateLoans(DateOnly today)
    {
        return new List<Loan>
        {
            // Marco Baumgartner (Erwachsen): 4 aktive Ausleihen
            new() { Id = 1, MemberId = 5, MediumId = 102, LoanDate = today.AddDays(-10), DueDate = today.AddDays(18) },
            new() { Id = 2, MemberId = 5, MediumId = 104, LoanDate = today.AddDays(-10), DueDate = today.AddDays(18) },
            new() { Id = 3, MemberId = 5, MediumId = 109, LoanDate = today.AddDays(-3),  DueDate = today.AddDays(25) },
            new() { Id = 4, MemberId = 5, MediumId = 301, LoanDate = today.AddDays(-3),  DueDate = today.AddDays(11) },

            // Nina Hess (Kind): 2 aktive Ausleihen
            new() { Id = 5, MemberId = 6, MediumId = 105, LoanDate = today.AddDays(-5),  DueDate = today.AddDays(23) },
            new() { Id = 6, MemberId = 6, MediumId = 203, LoanDate = today.AddDays(-2),  DueDate = today.AddDays(5) },

            // Peter Odermatt: Buch 5 Tage überfällig
            new() { Id = 7, MemberId = 3, MediumId = 108, LoanDate = today.AddDays(-33), DueDate = today.AddDays(-5) },

            // Lea Zimmermann (Kind): Zeitschrift 2 Tage überfällig
            new() { Id = 10, MemberId = 7, MediumId = 302, LoanDate = today.AddDays(-16), DueDate = today.AddDays(-2) },

            // Anna Meier: DVD heute fällig, Buch bereits zweimal verlängert
            new() { Id = 8, MemberId = 1, MediumId = 201, LoanDate = today.AddDays(-7),  DueDate = today },
            new() { Id = 9, MemberId = 1, MediumId = 107, LoanDate = today.AddDays(-60), DueDate = today.AddDays(24), ExtensionCount = 2 }
        };
    }
}
