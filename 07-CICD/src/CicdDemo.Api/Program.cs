var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "CICD Demo API", Version = "v1" }));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => new
{
    message = "Session 12: CI/CD for ASP.NET Core",
    environment = app.Environment.EnvironmentName,
    version = "1.0.0"
});

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
    .WithName("HealthCheck");

app.Run();

// Expose for WebApplicationFactory<Program> in integration tests
public partial class Program { }
