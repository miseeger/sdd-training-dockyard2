using System.Globalization;
using Dockyard.Core.Customers;
using Dockyard.Core.DockSchedule;
using Dockyard.Core.Projects;
using Dockyard.Core.Ships;
using Microsoft.EntityFrameworkCore;

namespace Dockyard.Data.Seed;

/// <summary>
/// Beispieldaten für Entwicklung und Schulung: der Projektbestand der GSC seit Mai 2023.
/// Läuft nur in Development und nur auf einer leeren Datenbank.
/// </summary>
internal static class DevelopmentData
{
    public static async Task SeedIfEmptyAsync(DockyardDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Customers.AnyAsync(cancellationToken))
        {
            return;
        }

        var nsl = new Customer("NSL", "Nebelstern Logistik");
        var kba = new Customer("KBA", "Kuiper Bergbau AG") { Notes = "Bergbaugesellschaft, Schiffe kommen meist mit Erzresten im Frachtraum." };
        var hfl = new Customer("HFL", "Helix Frachtlinien");
        context.Customers.AddRange(nsl, kba, hfl);
        await context.SaveChangesAsync(cancellationToken);

        var albatros = new Ship(nsl.Id, "ALB", "Albatros", "Frachter");
        var kormoran = new Ship(nsl.Id, "KOR", "Kormoran", "Frachter");
        var tiefgrund = new Ship(kba.Id, "TG3", "Tiefgrund III", "Erzfrachter");
        var perihel = new Ship(hfl.Id, "PER", "Perihel", "Containerschiff");
        var aphel = new Ship(hfl.Id, "APH", "Aphel", "Containerschiff");
        context.Ships.AddRange(albatros, kormoran, tiefgrund, perihel, aphel);
        await context.SaveChangesAsync(cancellationToken);

        var projects = new Dictionary<string, Project>();

        Project Add(Ship ship, string customerCode, int number, string title, string start, string end)
        {
            var key = ProjectKey.Create(customerCode, ship.Code, number);
            var project = new Project(key, ship.Id, title, D(start), D(end));
            projects[key.Value] = project;
            context.Projects.Add(project);
            return project;
        }

        static void Completed(Project project, string completedOn)
        {
            project.Start();
            var date = D(completedOn);
            project.Complete(date, date);
        }

        Completed(Add(kormoran, "NSL", 1, "Jahresinspektion Kormoran 2023", "2023-06-05", "2023-06-16"), "2023-06-15");
        Completed(Add(kormoran, "NSL", 2, "Andockklammern tauschen", "2023-09-11", "2023-09-22"), "2023-09-22");
        Completed(Add(kormoran, "NSL", 3, "Kühlkreislauf spülen", "2024-02-05", "2024-02-09"), "2024-02-09");
        Completed(Add(kormoran, "NSL", 4, "Jahresinspektion Kormoran 2024", "2024-06-03", "2024-06-14"), "2024-06-14");
        Completed(Add(kormoran, "NSL", 5, "Hüllenprüfung nach Mikrometeoriteneinschlag", "2024-10-14", "2024-10-25"), "2024-10-30");
        Completed(Add(kormoran, "NSL", 6, "Jahresinspektion Kormoran 2025", "2025-06-02", "2025-06-13"), "2025-06-12");
        Completed(Add(kormoran, "NSL", 7, "Navigationssensoren kalibrieren", "2025-11-10", "2025-11-14"), "2025-11-14");
        Add(kormoran, "NSL", 8, "Jahresinspektion Kormoran 2026", "2026-10-12", "2026-10-30").Start();
        Add(albatros, "NSL", 1, "Antriebswartung Albatros", "2026-10-19", "2026-11-06").Start();

        Completed(Add(tiefgrund, "KBA", 1, "Bohrkopfaufnahme verstärken", "2023-07-03", "2023-07-28"), "2023-07-28");
        Completed(Add(tiefgrund, "KBA", 2, "Schildgenerator prüfen", "2024-03-04", "2024-03-08"), "2024-03-08");
        Completed(Add(tiefgrund, "KBA", 3, "Frachtraum-Druckprobe", "2025-01-13", "2025-01-17"), "2025-01-17");
        Add(tiefgrund, "KBA", 4, "Schildgenerator-Kalibrierung Tiefgrund III", "2026-10-05", "2026-11-13").Start();
        Add(tiefgrund, "KBA", 5, "Reaktorinspektion", "2027-01-11", "2027-01-22");

        Completed(Add(aphel, "HFL", 1, "Übernahmeinspektion Aphel", "2023-05-15", "2023-05-26"), "2023-05-26");
        Completed(Add(aphel, "HFL", 2, "Kühlkreislauf spülen", "2023-08-21", "2023-08-25"), "2023-08-25");
        Completed(Add(aphel, "HFL", 3, "Andockklammern tauschen", "2023-12-04", "2023-12-15"), "2023-12-15");
        Completed(Add(aphel, "HFL", 4, "Jahresinspektion Aphel 2024", "2024-05-13", "2024-05-24"), "2024-05-24");
        Completed(Add(aphel, "HFL", 5, "Navigationssensoren kalibrieren", "2024-08-19", "2024-08-23"), "2024-08-23");
        Completed(Add(aphel, "HFL", 6, "Hüllenprüfung", "2025-02-10", "2025-02-21"), "2025-02-21");
        Completed(Add(aphel, "HFL", 7, "Jahresinspektion Aphel 2025", "2025-05-12", "2025-05-23"), "2025-05-23");
        Completed(Add(aphel, "HFL", 8, "Lebenserhaltung prüfen", "2025-10-06", "2025-10-10"), "2025-10-10");
        Add(aphel, "HFL", 9, "Reaktorinspektion", "2026-02-09", "2026-02-20").Cancel("Vom Kunden auf 2027 verschoben", D("2026-01-26"));
        Add(aphel, "HFL", 10, "Jahresinspektion Aphel 2026", "2026-11-02", "2026-11-13");

        Completed(Add(perihel, "HFL", 1, "Übernahmeinspektion Perihel", "2025-04-07", "2025-04-18"), "2025-04-17");
        // Geplantes Ende im Dezember wegen einer Nachprüfung, die später entfiel; abgeschlossen im März.
        Completed(Add(perihel, "HFL", 2, "Lebenserhaltung prüfen Perihel", "2026-03-09", "2026-12-15"), "2026-03-18");
        Add(perihel, "HFL", 3, "Antriebswartung Perihel", "2026-11-23", "2026-12-04");

        await context.SaveChangesAsync(cancellationToken);

        context.DockAssignments.AddRange(
            Assignment(2, projects["NSL-KOR-04"], "2024-06-03", "2024-06-14"),
            Assignment(2, projects["NSL-KOR-05"], "2024-10-14", "2024-10-30"),
            Assignment(2, projects["NSL-KOR-06"], "2025-06-02", "2025-06-13"),
            Assignment(2, projects["NSL-KOR-07"], "2025-11-10", "2025-11-14"),
            Assignment(2, projects["NSL-KOR-08"], "2026-10-12", "2026-10-30"),
            Assignment(3, projects["NSL-ALB-01"], "2026-10-19", "2026-11-06"),
            Assignment(1, projects["KBA-TG3-02"], "2024-03-04", "2024-03-08"),
            Assignment(1, projects["KBA-TG3-03"], "2025-01-13", "2025-01-17"),
            Assignment(1, projects["KBA-TG3-04"], "2026-10-05", "2026-11-13"),
            Assignment(4, projects["HFL-APH-03"], "2023-12-04", "2023-12-15"),
            Assignment(4, projects["HFL-APH-04"], "2024-05-13", "2024-05-24"),
            Assignment(4, projects["HFL-APH-05"], "2024-08-19", "2024-08-23"),
            Assignment(4, projects["HFL-APH-06"], "2025-02-10", "2025-02-21"),
            Assignment(4, projects["HFL-APH-07"], "2025-05-12", "2025-05-23"),
            Assignment(4, projects["HFL-APH-08"], "2025-10-06", "2025-10-10"),
            Assignment(4, projects["HFL-APH-10"], "2026-11-02", "2026-11-13"),
            Assignment(3, projects["HFL-PER-01"], "2025-04-07", "2025-04-18"),
            Assignment(3, projects["HFL-PER-02"], "2026-03-09", "2026-03-20"),
            Assignment(2, projects["HFL-PER-03"], "2026-11-23", "2026-12-04"));

        await context.SaveChangesAsync(cancellationToken);
    }

    private static DateOnly D(string isoDate) => DateOnly.ParseExact(isoDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static DockAssignment Assignment(int dockId, Project project, string from, string to) =>
        new(dockId, project.Id, D(from), D(to));
}
