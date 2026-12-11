using CourseDemo.Application;

namespace CourseDemo.WebApi.Endpoints;

public static class WorkshopEndpoints
{
    public static IEndpointRouteBuilder MapWorkshopEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", () => Results.Content(
            "<html lang='uk'><meta charset='utf-8'><title>WorkshopDemo</title><h1>Майстер-класи</h1><p>API для реєстрації учасників на практичні майстер-класи.</p><a href='/workshops'>Переглянути майстер-класи (JSON)</a></html>",
            "text/html; charset=utf-8"));
        endpoints.MapGet("/workshops", (IWorkshopService service, CancellationToken ct) => service.List(ct));
        endpoints.MapGet("/workshops/{id:guid}", (Guid id, IWorkshopService service, CancellationToken ct) => service.Get(id, ct));
        endpoints.MapPost("/workshops", async (CreateWorkshopRequest request, IWorkshopService service, CancellationToken ct) =>
        {
            var workshop = await service.Create(request.Title, request.Description, request.Capacity, ct);
            return Results.Created($"/workshops/{workshop.Id}", workshop);
        });
        endpoints.MapPost("/workshops/{id:guid}/registrations", (Guid id, RegisterAttendeeRequest request, IWorkshopService service, CancellationToken ct) =>
            service.Register(id, request.AttendeeId, ct));
        return endpoints;
    }
}

public sealed record CreateWorkshopRequest(string? Title, string? Description, int Capacity);
public sealed record RegisterAttendeeRequest(Guid AttendeeId);
