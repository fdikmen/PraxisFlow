using Microsoft.EntityFrameworkCore;
using PraxisFlow.Domain;

namespace PraxisFlow.Infrastructure;
public static class SeedData
{
    public static async Task InitializeAsync(PraxisDbContext db, CancellationToken ct)
    {
        // Migrations are the single schema authority; EnsureCreated would bypass migration history.
        await db.Database.MigrateAsync(ct);
        if (await db.Patients.AnyAsync(ct)) return;
        var anna = new Patient("Anna", "Schmidt", new DateOnly(1987, 4, 12), "anna.schmidt@example.test", "+49 30 5550101");
        var lukas = new Patient("Lukas", "Weber", new DateOnly(1979, 9, 3), "lukas.weber@example.test", "+49 30 5550102");
        db.Patients.AddRange(anna, lukas);
        db.Appointments.Add(new Appointment(anna.Id, "Dr. Miriam Keller", DateTime.UtcNow.Date.AddDays(1).AddHours(9), DateTime.UtcNow.Date.AddDays(1).AddHours(9.5), "Kontrolltermin"));
        db.Activities.Add(new ActivityLog("seed", "DemoDataInitialized", "synthetic demo data"));
        await db.SaveChangesAsync(ct);
    }
}
