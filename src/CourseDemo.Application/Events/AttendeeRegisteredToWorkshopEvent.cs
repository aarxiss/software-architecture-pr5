namespace CourseDemo.Application.Events;

public sealed record AttendeeRegisteredToWorkshopEvent(
    Guid WorkshopId,
    Guid AttendeeId,
    DateTimeOffset OccurredAtUtc);
