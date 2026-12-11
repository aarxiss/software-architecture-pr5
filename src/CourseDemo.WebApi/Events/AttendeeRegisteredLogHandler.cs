using CourseDemo.Application.Events;

namespace CourseDemo.WebApi.Events;

public sealed class AttendeeRegisteredLogHandler(ILogger<AttendeeRegisteredLogHandler> logger)
    : IEventHandler<AttendeeRegisteredToWorkshopEvent>
{
    public Task Handle(AttendeeRegisteredToWorkshopEvent eventData, CancellationToken ct = default)
    {
        logger.LogInformation("Учасник {AttendeeId} зареєстрований на майстер-клас {WorkshopId}",
            eventData.AttendeeId, eventData.WorkshopId);
        return Task.CompletedTask;
    }
}
