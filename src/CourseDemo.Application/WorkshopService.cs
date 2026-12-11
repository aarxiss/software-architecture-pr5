using CourseDemo.Domain;
using CourseDemo.Application.Events;

namespace CourseDemo.Application;

public sealed record WorkshopDto(Guid Id, string Title, string Description, int Capacity, Guid[] AttendeeIds);

public sealed class WorkshopNotFoundException() : Exception("Майстер-клас не знайдено.");

public sealed class ConcurrentChangeException() : Exception("Дані майстер-класу змінилися паралельно. Оновіть сторінку та повторіть запит.");
public sealed class WorkshopService(
    IWorkshopRepository workshops,
    IUnitOfWork unitOfWork,
    IEventPublisher eventPublisher,
    TimeProvider timeProvider) : IWorkshopService
{
    public async Task<IReadOnlyList<WorkshopDto>> List(CancellationToken ct = default) =>
        (await workshops.ListAsync(ct)).Select(ToDto).ToArray();

    public async Task<WorkshopDto> Get(Guid id, CancellationToken ct = default) =>
        ToDto(await workshops.FindAsync(id, ct) ?? throw new WorkshopNotFoundException());

    public async Task<WorkshopDto> Create(string? title, string? description, int capacity, CancellationToken ct = default)
    {
        var workshop = new Workshop(new WorkshopTitle(title), description, capacity);
        await workshops.AddAsync(workshop, ct);
        await unitOfWork.SaveChangesAsync(ct);
        await eventPublisher.Publish(new WorkshopCreatedEvent(workshop.Id, workshop.Title.Value,
            workshop.Capacity, timeProvider.GetUtcNow()), ct);
        return ToDto(workshop);
    }

    public async Task<WorkshopDto> Register(Guid workshopId, Guid attendeeId, CancellationToken ct = default)
    {
        var workshop = await workshops.FindAsync(workshopId, ct) ?? throw new WorkshopNotFoundException();
        workshop.RegisterAttendee(attendeeId);
        await unitOfWork.SaveChangesAsync(ct);
        await eventPublisher.Publish(new AttendeeRegisteredToWorkshopEvent(workshop.Id, attendeeId,
            timeProvider.GetUtcNow()), ct);
        return ToDto(workshop);
    }

    private static WorkshopDto ToDto(Workshop workshop) => new(workshop.Id, workshop.Title.Value,
        workshop.Description, workshop.Capacity, workshop.Registrations.Select(x => x.AttendeeId).ToArray());
}
