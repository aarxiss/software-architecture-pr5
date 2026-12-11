using CourseDemo.Application;
using CourseDemo.Domain;
using Microsoft.EntityFrameworkCore;

namespace CourseDemo.Infrastructure;

public sealed class SqliteWorkshopRepository(WorkshopDbContext db) : IWorkshopRepository
{
    public async Task<IReadOnlyList<Workshop>> ListAsync(CancellationToken ct = default) =>
        await db.Workshops.Include(x => x.Registrations).AsNoTracking().OrderBy(x => x.Id).ToListAsync(ct);

    public Task<Workshop?> FindAsync(Guid id, CancellationToken ct = default) =>
        db.Workshops.Include(x => x.Registrations).SingleOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(Workshop workshop, CancellationToken ct = default)
    {
        await db.Workshops.AddAsync(workshop, ct);
    }
}
