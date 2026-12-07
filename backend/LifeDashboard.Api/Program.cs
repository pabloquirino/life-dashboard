using LifeDashboard.Api.Features.Health;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapHealthEndpoints();

app.Run();
