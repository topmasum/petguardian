using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using PetGuardian.API.Middleware;
using PetGuardian.Infrastructure;
using PetGuardian.Infrastructure.Persistence;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services (dependency injection registrations) ----------

// Logging: Serilog reads its settings from appsettings.json.
builder.Services.AddSerilog((services, loggerConfig) => loggerConfig
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

builder.Services.AddControllers();

// Every error response uses the ProblemDetails format and includes a traceId.
builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// OpenAPI document (served at /openapi/v1.json).
builder.Services.AddOpenApi();

// CORS: only the origins listed in configuration may call this API from a browser.
const string FrontendCorsPolicy = "Frontend";
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
    options.AddPolicy(FrontendCorsPolicy, policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()));

// Infrastructure: database (and later storage, auth helpers).
builder.Services.AddInfrastructure();

// Health checks: the "ready" tag means "needed before we can serve traffic".
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database", tags: ["ready"]);

// ---------- HTTP pipeline (order matters!) ----------

var app = builder.Build();

app.UseExceptionHandler();      // 1. Catch errors from everything below
app.UseStatusCodePages();       // 2. Give empty 404/405 responses a ProblemDetails body
app.UseSerilogRequestLogging(); // 3. One clean log line per request

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "PetGuardian API v1"));
}

app.UseCors(FrontendCorsPolicy);
app.UseAuthorization();         // Authentication gets added before this in Phase 2

app.MapControllers();

// Liveness: is the process running? (no database check)
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });

// Readiness: can we reach the database?
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.Run();

// Makes Program visible to the integration test project (WebApplicationFactory).
public partial class Program { }