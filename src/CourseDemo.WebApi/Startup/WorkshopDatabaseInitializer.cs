using CourseDemo.Domain;
using CourseDemo.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace CourseDemo.WebApi.Startup;

public sealed class WorkshopDatabaseInitializer(WorkshopDbContext db)
{
    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await db.Database.EnsureCreatedAsync(ct);
        if (await db.Workshops.AnyAsync(ct)) return;

        db.Workshops.Add(new Workshop(
            new WorkshopTitle("Основи кераміки"),
            "Практичний майстер-клас для початківців",
            2));
        await db.SaveChangesAsync(ct);
    }
}
