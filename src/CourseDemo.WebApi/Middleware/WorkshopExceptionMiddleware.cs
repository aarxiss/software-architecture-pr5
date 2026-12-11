using CourseDemo.Application;
using CourseDemo.Domain;

namespace CourseDemo.WebApi.Middleware;

public sealed class WorkshopExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (ex is DomainRuleException or WorkshopNotFoundException or ConcurrentChangeException)
        {
            context.Response.StatusCode = ex switch
            {
                WorkshopNotFoundException => StatusCodes.Status404NotFound,
                ConcurrentChangeException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            };
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
    }
}
