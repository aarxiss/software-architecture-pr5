using CourseDemo.Domain;

namespace CourseDemo.Application;

public interface IWorkshopRepository
{
    Task<IReadOnlyList<Workshop>> ListAsync(CancellationToken ct = default);
    Task<Workshop?> FindAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Workshop workshop, CancellationToken ct = default);
}
