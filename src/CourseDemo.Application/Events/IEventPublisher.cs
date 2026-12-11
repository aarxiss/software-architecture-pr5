namespace CourseDemo.Application.Events;

public interface IEventPublisher
{
    Task Publish<TEvent>(TEvent eventData, CancellationToken ct = default) where TEvent : notnull;
}
