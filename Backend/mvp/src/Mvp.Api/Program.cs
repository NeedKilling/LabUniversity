using Mvp.Api.Endpoints;
using Mvp.Application;
using Mvp.Infrastructure;
using Mvp.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");

app.MapItemEndpoints();

app.Run();

/// <summary>
/// Открыт для тестов: WebApplicationFactory требует доступ к типу Program.
/// </summary>
public partial class Program;
