namespace CourseDemo.Application.Events;

public interface IEventHandlerDispatcher
{
    Type EventType { get; }
    Task Dispatch(object eventData, CancellationToken ct = default);
}
