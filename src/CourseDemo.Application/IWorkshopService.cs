namespace CourseDemo.Application;

public interface IWorkshopService
{
    Task<IReadOnlyList<WorkshopDto>> List(CancellationToken ct = default);
    Task<WorkshopDto> Get(Guid id, CancellationToken ct = default);
    Task<WorkshopDto> Create(string? title, string? description, int capacity, CancellationToken ct = default);
    Task<WorkshopDto> Register(Guid workshopId, Guid attendeeId, CancellationToken ct = default);
}
