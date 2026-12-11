using CourseDemo.Application;
using CourseDemo.Application.Events;
using CourseDemo.Domain;
using CourseDemo.Infrastructure;
using Microsoft.EntityFrameworkCore;

var passed = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception($"FAIL: {name}");
    Console.WriteLine($"PASS: {name}");
    passed++;
}
void Reject(Action action, string name)
{
    try { action(); }
    catch (DomainRuleException) { Check(true, name); return; }
    throw new Exception($"FAIL: {name}: operation was accepted");
}

Reject(() => new WorkshopTitle("  "), "Порожню назву відхилено");
Check(new WorkshopTitle(" Гончарство ") == new WorkshopTitle("Гончарство"), "Value Object нормалізує пробіли й порівнює значення");
Reject(() => new Workshop(new WorkshopTitle("Гончарство"), "", 0), "Нульова місткість відхилена");
var workshop = new Workshop(new WorkshopTitle("Гончарство"), "", 1);
var attendee = Guid.NewGuid();
Reject(() => workshop.RegisterAttendee(Guid.Empty), "Порожній Id учасника відхилено");
workshop.RegisterAttendee(attendee);
Check(workshop.Registrations.Count == 1, "Першу реєстрацію прийнято");
Reject(() => workshop.RegisterAttendee(attendee), "Повторну реєстрацію відхилено");
Reject(() => workshop.RegisterAttendee(Guid.NewGuid()), "Перевищення місткості відхилено");
Check(workshop.Registrations.Count == 1, "Відхилені операції не змінюють агрегат");
Entity entity = workshop;
Check(entity.Describe() == "Гончарство: 1/1", "Поліморфний Describe повертає стан агрегату");

var file = Path.Combine(Path.GetTempPath(), $"workshop-check-{Guid.NewGuid():N}.db");
var publishedEvents = new RecordingEventPublisher();
var fixedTime = new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);
var clock = new FixedTimeProvider(fixedTime);
var options = new DbContextOptionsBuilder<WorkshopDbContext>().UseSqlite($"Data Source={file};Pooling=False").Options;
try
{
    Guid id;
    await using (var db = new WorkshopDbContext(options))
    {
        await db.Database.EnsureCreatedAsync();
        var service = new WorkshopService(new SqliteWorkshopRepository(db), new EfUnitOfWork(db), publishedEvents, clock);
        id = (await service.Create("Кераміка для початківців", "Практика", 2)).Id;
        await service.Register(id, attendee);
    }
    await using (var db = new WorkshopDbContext(options))
    {
        var service = new WorkshopService(new SqliteWorkshopRepository(db), new EfUnitOfWork(db), new RecordingEventPublisher(), clock);
        var saved = await service.Get(id);
        Check(saved.AttendeeIds.SequenceEqual(new[] { attendee }), "Реєстрація збережена після повторного відкриття БД");
        try { await service.Register(id, attendee); throw new Exception("Duplicate accepted after reload"); }
        catch (DomainRuleException) { Check(true, "Доменне правило діє після відновлення агрегату"); }
        try { await service.Get(Guid.NewGuid()); throw new Exception("Missing workshop accepted"); }
        catch (WorkshopNotFoundException) { Check(true, "Відсутній майстер-клас повертає доменну помилку"); }
    }

    Check(publishedEvents.Events.OfType<WorkshopCreatedEvent>().Any(x => x.WorkshopId == id),
        "Після збереження майстер-класу опубліковано подію створення");
    Check(publishedEvents.Events.OfType<WorkshopCreatedEvent>().Single(x => x.WorkshopId == id).OccurredAtUtc == fixedTime,
        "Час події створення отримано через абстракцію годинника");
    Check(publishedEvents.Events.OfType<AttendeeRegisteredToWorkshopEvent>()
            .Any(x => x.WorkshopId == id && x.AttendeeId == attendee),
        "Після збереження реєстрації опубліковано подію учасника");
    Check(publishedEvents.Events.OfType<AttendeeRegisteredToWorkshopEvent>()
            .Single(x => x.WorkshopId == id && x.AttendeeId == attendee).OccurredAtUtc == fixedTime,
        "Час події реєстрації отримано через абстракцію годинника");

    await using var first = new WorkshopDbContext(options);
    await using var second = new WorkshopDbContext(options);
    var firstStore = new SqliteWorkshopRepository(first);
    var secondStore = new SqliteWorkshopRepository(second);
    var firstUnitOfWork = new EfUnitOfWork(first);
    var secondUnitOfWork = new EfUnitOfWork(second);
    var firstCopy = (await firstStore.FindAsync(id))!;
    var secondCopy = (await secondStore.FindAsync(id))!;
    firstCopy.RegisterAttendee(Guid.NewGuid());
    secondCopy.RegisterAttendee(Guid.NewGuid());
    await firstUnitOfWork.SaveChangesAsync();
    try { await secondUnitOfWork.SaveChangesAsync(); throw new Exception("Concurrent update accepted"); }
    catch (ConcurrentChangeException) { Check(true, "Паралельна реєстрація не створює зайвих місць"); }
    await using var verify = new WorkshopDbContext(options);
    Check((await new WorkshopService(new SqliteWorkshopRepository(verify), new EfUnitOfWork(verify), new RecordingEventPublisher(), clock).Get(id)).AttendeeIds.Length == 2,
        "Після конфлікту у БД залишаються дві реєстрації");
}
finally { if (File.Exists(file)) File.Delete(file); }

Console.WriteLine($"Усі {passed} перевірок пройдено.");

sealed class RecordingEventPublisher : IEventPublisher
{
    public List<object> Events { get; } = [];

    public Task Publish<TEvent>(TEvent eventData, CancellationToken ct = default) where TEvent : notnull
    {
        Events.Add(eventData);
        return Task.CompletedTask;
    }
}

sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
