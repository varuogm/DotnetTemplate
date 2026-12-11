using EmployeeLearning.Application.DependencyInjection;
using EmployeeLearning.Application.Endpoints.Employees.CreateEmployee;
using EmployeeLearning.Infrastructure.DependencyInjection;
using EmployeeLearning.Persistence.Configuration;
using EmployeeLearning.Persistence.DependencyInjection;
using EmployeeLearning.Shared.Infrastructure.Configuration.Auth;
using EmployeeLearning.Shared.Infrastructure.Configuration.Cache;
using EmployeeLearning.Shared.Infrastructure.Configuration.Web;
using EmployeeLearning.Shared.Infrastructure.DependencyInjection;
using EmployeeLearning.Shared.Infrastructure.Logging;
using EmployeeLearning.Shared.Infrastructure.Middleware;
using EmployeeLearning.WebApi.Configuration;
using Serilog;

// ---------------------------------------------------------------------------
// Bootstrap logging (before host build)
// ---------------------------------------------------------------------------
SerilogLoggingExtensions.ConfigureBootstrapLogger();

try
{
    // -----------------------------------------------------------------------
    // CLI: database schema only (make db-init / --db-init)
    // -----------------------------------------------------------------------
    if (args.Contains("--db-init", StringComparer.Ordinal))
    {
        await RunDatabaseInitializerAsync(args);
        return;
    }

    // -----------------------------------------------------------------------
    // Host builder
    // -----------------------------------------------------------------------
    var builder = WebApplication.CreateBuilder(args);
    builder.AddEmployeeLearningSerilog(typeof(Program).Assembly);

    // -----------------------------------------------------------------------
    // Configuration-bound options
    // -----------------------------------------------------------------------
    builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.SectionName));

    // -----------------------------------------------------------------------
    // Cross-cutting + application composition (bus → app → persistence → cache)
    // -----------------------------------------------------------------------
    builder.Services.AddRequestBusAndPipelines();
    builder.Services.AddApplicationDependencies();
    builder.Services.AddPersistence(builder.Configuration);
    builder.Services.AddInfrastructure();
    builder.Services.AddHybridFusionCache(builder.Configuration);

    AuthOptions authConfiguration = builder.Configuration
        .GetSection(AuthOptions.SectionName)
        .Get<AuthOptions>() ?? new AuthOptions();

    builder.Services.AddEmployeeLearningSwagger(authConfiguration.AuthTokenHeaderName);

    var app = builder.Build();

    // -----------------------------------------------------------------------
    // HTTP pipeline
    // -----------------------------------------------------------------------
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Dotnet Template — Employee API v1");
    });

    app.UseMiddleware<HttpErrorMiddleware>();
    app.UseMiddleware<AuthTokenMiddleware>();
    app.UseSerilogRequestLogging();

    // -----------------------------------------------------------------------
    // SQLite schema (idempotent)
    // -----------------------------------------------------------------------
    var databaseInitializer = app.Services.GetRequiredService<DatabaseInitializer>();
    await databaseInitializer.InitializeAsync();

    // -----------------------------------------------------------------------
    // Endpoints
    // -----------------------------------------------------------------------
    app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
    app.MapEndpoints(typeof(CreateEmployeeCommand).Assembly);

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}

// ---------------------------------------------------------------------------
// db-init helper (no Kestrel)
// ---------------------------------------------------------------------------
static async Task RunDatabaseInitializerAsync(string[] args)
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddPersistence(builder.Configuration);
    var app = builder.Build();
    var databaseInitializer = app.Services.GetRequiredService<DatabaseInitializer>();
    await databaseInitializer.InitializeAsync();
    Log.Information("Database schema initialized.");
}