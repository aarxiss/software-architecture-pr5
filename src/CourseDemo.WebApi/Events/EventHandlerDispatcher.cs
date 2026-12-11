using CourseDemo.Application.Events;

namespace CourseDemo.WebApi.Events;

public sealed class EventHandlerDispatcher<TEvent>(IEnumerable<IEventHandler<TEvent>> handlers)
    : IEventHandlerDispatcher where TEvent : notnull
{
    public Type EventType => typeof(TEvent);

    public async Task Dispatch(object eventData, CancellationToken ct = default)
    {
        if (eventData is not TEvent typedEvent)
            throw new ArgumentException($"Очікувалася подія типу {typeof(TEvent).Name}.", nameof(eventData));

        foreach (var handler in handlers)
        {
            ct.ThrowIfCancellationRequested();
            await handler.Handle(typedEvent, ct);
        }
    }
}
