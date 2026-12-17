using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EmployeeLearning.WebApi.Configuration;

public static class OpenApiExtensions
{
    //testing Comment
    public const string ApiTitle = "Dotnet Template — Employee API";

    public const string AuthTokenSchemeName = "AuthToken";

    public static IServiceCollection AddEmployeeLearningSwagger(
        this IServiceCollection services,
        string authTokenHeaderName)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = ApiTitle,
                Description =
                    "DotnetTemplate repo sample: vertical slices, IRequestBus, validation pipeline, authtoken header.",
            });

            options.AddSecurityDefinition(AuthTokenSchemeName, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Name = authTokenHeaderName,
                Description =
                    $"Send the shared learning token in the `{authTokenHeaderName}` header (Authorize in Swagger UI).",
            });

            options.OperationFilter<AuthTokenOperationFilter>();
        });

        return services;
    }

    private sealed class AuthTokenOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = AuthTokenSchemeName,
                        },
                    },
                    Array.Empty<string>()
                },
            });
        }
    }
}