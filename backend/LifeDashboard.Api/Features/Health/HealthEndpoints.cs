namespace LifeDashboard.Api.Features.Health;

public static class HealthEndpoints
{
    // Rota simples para confirmar que a API está no ar.
    public static void MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
    }
}
