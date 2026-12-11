namespace CourseDemo.Domain;
public abstract class Entity
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public virtual string Describe() => $"Entity {Id}";
}

