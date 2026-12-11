namespace CourseDemo.Domain;
public sealed record WorkshopTitle
{
    public string Value { get; }

    public WorkshopTitle(string? value)
    {
        var normalized = value?.Trim();
        if (string.IsNullOrEmpty(normalized) || normalized.Length > 120)
            throw new DomainRuleException("Назва майстер-класу має містити від 1 до 120 символів.");
        Value = normalized;
    }

    public override string ToString() => Value;
}
