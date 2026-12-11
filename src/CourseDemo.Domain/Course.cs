namespace CourseDemo.Domain;
public sealed class Workshop : Entity
{
    private readonly List<Registration> _registrations = [];

    public WorkshopTitle Title { get; private set; } = null!;
    public string Description { get; private set; } = "";
    public int Capacity { get; private set; }
    public int Version { get; private set; }
    public IReadOnlyCollection<Registration> Registrations => _registrations.AsReadOnly();

    private Workshop() { }

    public Workshop(WorkshopTitle title, string? description, int capacity)
    {
        ArgumentNullException.ThrowIfNull(title);
        if (capacity < 1)
            throw new DomainRuleException("Кількість місць має бути більшою за нуль.");
        Title = title;
        Description = description?.Trim() ?? "";
        Capacity = capacity;
    }

    public void RegisterAttendee(Guid attendeeId)
    {
        if (attendeeId == Guid.Empty)
            throw new DomainRuleException("Потрібен непорожній ідентифікатор учасника.");
        if (_registrations.Any(x => x.AttendeeId == attendeeId))
            throw new DomainRuleException("Цей учасник уже зареєстрований на майстер-клас.");
        if (_registrations.Count >= Capacity)
            throw new DomainRuleException("На майстер-класі більше немає вільних місць.");

        _registrations.Add(new Registration(attendeeId));
        Version++;
    }

    public override string Describe() => $"{Title.Value}: {_registrations.Count}/{Capacity}";
}
