namespace Payroll.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", () => Results.Ok(new
        {
            Status = "Healthy",
            TimestampUtc = DateTime.UtcNow
        }))
        .WithName("GetHealth")
        .WithSummary("Health check endpoint")
        .WithTags("Health");

        return app;
    }
}
