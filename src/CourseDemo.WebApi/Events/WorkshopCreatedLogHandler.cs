using CourseDemo.Application.Events;

namespace CourseDemo.WebApi.Events;

public sealed class WorkshopCreatedLogHandler(ILogger<WorkshopCreatedLogHandler> logger)
    : IEventHandler<WorkshopCreatedEvent>
{
    public Task Handle(WorkshopCreatedEvent eventData, CancellationToken ct = default)
    {
        logger.LogInformation("Створено майстер-клас {WorkshopId}: {Title}, місць: {Capacity}",
            eventData.WorkshopId, eventData.Title, eventData.Capacity);
        return Task.CompletedTask;
    }
}
