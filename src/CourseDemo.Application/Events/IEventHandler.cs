namespace CourseDemo.Application.Events;

public interface IEventHandler<in TEvent> where TEvent : notnull
{
    Task Handle(TEvent eventData, CancellationToken ct = default);
}
