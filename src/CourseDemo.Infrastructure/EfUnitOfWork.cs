using CourseDemo.Application;
using Microsoft.EntityFrameworkCore;

namespace CourseDemo.Infrastructure;

public sealed class EfUnitOfWork(WorkshopDbContext db) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrentChangeException();
        }
    }
}
