using LifeDashboard.Api.Data;
using LifeDashboard.Api.Features.Health;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// A conexão vem do docker-compose (Docker) ou do user-secrets (dotnet run).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Aplica as migrations pendentes ao subir, para o banco ficar sempre atualizado.
// Os testes rodam no ambiente "Testing", sem banco, e pulam este passo.
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.MapHealthEndpoints();

app.Run();
