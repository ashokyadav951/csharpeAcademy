using System.Threading.RateLimiting;
using CSharpAcademy.API.Middleware;
using CSharpAcademy.Data;
using CSharpAcademy.Data.Seed;
using CSharpAcademy.Services.Implementations;
using CSharpAcademy.Services.Interfaces;
using CSharpAcademy.Services.Options;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Controllers & OpenAPI
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "C# Learning Academy API", Version = "v1" });
});

// EF Core SQL Server
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Database connection string 'DefaultConnection' is not configured.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
    {
        sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
    }));

// Code Runner HTTP Client (NEVER execute user code inside this API process)
builder.Services.Configure<RunnerOptions>(builder.Configuration.GetSection(RunnerOptions.SectionName));
var runnerOptions = builder.Configuration.GetSection(RunnerOptions.SectionName).Get<RunnerOptions>() ?? new RunnerOptions();

builder.Services.AddHttpClient<ICodeExecutionService, CodeExecutionService>(client =>
{
    client.BaseAddress = new Uri(runnerOptions.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(runnerOptions.TimeoutSeconds);
});

// Application Services (DI)
builder.Services.AddScoped<IModuleService, ModuleService>();
builder.Services.AddScoped<ILessonService, LessonService>();
builder.Services.AddScoped<IExerciseService, ExerciseService>();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<IProgressService, ProgressService>();

// Per-IP Rate Limiting for code execution endpoints
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("CodeExecutePolicy", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "local",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 2
            }));
});

// CORS for Angular 20 UI
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200", "http://localhost:4201" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AcademyUi", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Global Exception Handling Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

// Health Check Endpoint
//app.MapGet("/health", () => Results.Ok(new { Service = "CSharpAcademy.API", Status = "Healthy", Timestamp = DateTime.UtcNow }));
// Health Check + Database Connectivity
app.MapGet("/health", async (AppDbContext dbContext) =>
{
    try
    {
        bool canConnect = await dbContext.Database.CanConnectAsync();

        return Results.Ok(new
        {
            Service = "CSharpAcademy.API",
            Status = canConnect ? "Healthy" : "Database Connection Failed",
            DatabaseConnected = canConnect,
            Timestamp = DateTime.UtcNow
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(
            title: "Database Connection Failed",
            detail: ex.Message,
            statusCode: 503
        );
    }
});
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AcademyUi");
app.UseRateLimiter();
app.MapControllers();

// Auto-apply migrations & seed idempotently on startup
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await DatabaseInitializer.SeedAsync(db);
        logger.LogInformation("Database migration and Module 01 seeding verified.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database initialization failed. Ensure SQL Server is running and connection string is valid.");
    }
}

app.Run();
