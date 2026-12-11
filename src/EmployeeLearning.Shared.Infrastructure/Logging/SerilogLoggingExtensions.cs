using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Serilog;
using Serilog.Templates;

namespace EmployeeLearning.Shared.Infrastructure.Logging;

public static class SerilogLoggingExtensions
{
    private const string Template =
        "{ {Timestamp:@t, Level:@l, Message:@m, SourceContext:@p['SourceContext'], ..@p} }\n";

    public static void ConfigureBootstrapLogger()
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console(new ExpressionTemplate(Template))
            .CreateBootstrapLogger();
    }

    public static WebApplicationBuilder AddEmployeeLearningSerilog(this WebApplicationBuilder builder, Assembly hostAssembly)
    {
        builder.Host.UseSerilog((ctx, services, config) => config
            .ReadFrom.Configuration(ctx.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console(new ExpressionTemplate(Template)));

        return builder;
    }
}