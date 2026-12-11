namespace CourseDemo.Application.Events;

public sealed record WorkshopCreatedEvent(
    Guid WorkshopId,
    string Title,
    int Capacity,
    DateTimeOffset OccurredAtUtc);
