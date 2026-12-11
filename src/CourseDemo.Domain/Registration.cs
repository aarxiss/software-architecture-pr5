namespace CourseDemo.Domain;
public sealed class Registration : Entity
{
    public Guid AttendeeId { get; private set; }

    private Registration() { }

    internal Registration(Guid attendeeId) => AttendeeId = attendeeId;
}
