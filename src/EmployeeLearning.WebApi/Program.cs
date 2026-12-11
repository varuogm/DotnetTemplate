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

SerilogLoggingExtensions.ConfigureBootstrapLogger();

try
{
    if (args.Contains("--db-init", StringComparer.Ordinal))
    {
        await RunDatabaseInitializerAsync(args);
        return;
    }

    var builder = WebApplication.CreateBuilder(args);
    builder.AddEmployeeLearningSerilog(typeof(Program).Assembly);

    builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.SectionName));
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

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee Learning API v1");
    });

    app.UseMiddleware<HttpErrorMiddleware>();
    app.UseMiddleware<AuthTokenMiddleware>();
    app.UseSerilogRequestLogging();

    var databaseInitializer = app.Services.GetRequiredService<DatabaseInitializer>();
    await databaseInitializer.InitializeAsync();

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

static async Task RunDatabaseInitializerAsync(string[] args)
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddPersistence(builder.Configuration);
    var app = builder.Build();
    var databaseInitializer = app.Services.GetRequiredService<DatabaseInitializer>();
    await databaseInitializer.InitializeAsync();
    Log.Information("Database schema initialized.");
}