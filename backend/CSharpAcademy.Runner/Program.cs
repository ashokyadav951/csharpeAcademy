using CSharpAcademy.Runner.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.Configure<SandboxOptions>(builder.Configuration.GetSection(SandboxOptions.SectionName));
builder.Services.AddSingleton<SandboxExecutionService>();

var app = builder.Build();

app.UseMiddleware<RunnerAuthMiddleware>();

app.MapGet("/health", () => Results.Ok(new
{
    Service = "CSharpAcademy.Runner",
    Status = "Healthy",
    Mode = "IsolatedSandbox",
    Timestamp = DateTime.UtcNow
}));

app.MapPost("/internal/execute", async (
    RunnerExecuteRequest request,
    SandboxExecutionService sandbox,
    CancellationToken ct) =>
{
    var result = await sandbox.ExecuteAsync(request, ct);
    return Results.Ok(result);
});

app.Run();
