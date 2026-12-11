using System.Net;
using EmployeeLearning.Shared.Domain;
using EmployeeLearning.Shared.Infrastructure.Configuration.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace EmployeeLearning.Shared.Infrastructure.Middleware;

public sealed class AuthTokenMiddleware(RequestDelegate next, IOptions<AuthOptions> authOptions)
{
    private static readonly string[] AnonymousPathPrefixes =
    [
        "/health",
        "/swagger",
    ];

    public async Task InvokeAsync(HttpContext httpContext)
    {
        AuthOptions options = authOptions.Value;
        if (!options.AuthTokenEnabled || IsAnonymousPath(httpContext.Request.Path))
        {
            await next(httpContext);
            return;
        }

        string headerName = options.AuthTokenHeaderName;
        if (!httpContext.Request.Headers.TryGetValue(headerName, out var headerValues)
            || string.IsNullOrWhiteSpace(headerValues.FirstOrDefault()))
        {
            throw new HttpError(
                HttpStatusCode.Unauthorized,
                "missing_authentication_token",
                "The authentication token was not provided.");
        }

        string providedToken = headerValues.ToString();
        if (!string.Equals(providedToken, options.ExpectedToken, StringComparison.Ordinal))
        {
            throw new HttpError(
                HttpStatusCode.Unauthorized,
                "invalid_authentication_token",
                "The authentication token is invalid.");
        }

        await next(httpContext);
    }

    private static bool IsAnonymousPath(PathString path)
    {
        string pathValue = path.Value ?? string.Empty;
        foreach (string prefix in AnonymousPathPrefixes)
        {
            if (pathValue.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}