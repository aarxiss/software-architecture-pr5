using CourseDemo.Application.Events;

namespace CourseDemo.WebApi.Events;

public sealed class EventPublisher(IEnumerable<IEventHandlerDispatcher> dispatchers) : IEventPublisher
{
    public async Task Publish<TEvent>(TEvent eventData, CancellationToken ct = default) where TEvent : notnull
    {
        foreach (var dispatcher in dispatchers.Where(x => x.EventType == typeof(TEvent)))
        {
            ct.ThrowIfCancellationRequested();
            await dispatcher.Dispatch(eventData, ct);
        }
    }
}
