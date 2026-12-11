using System.Net;
using EmployeeLearning.Shared.Contracts.Ports.Outbound.Security;
using EmployeeLearning.Shared.Domain;
using EmployeeLearning.Shared.Infrastructure.Configuration.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace EmployeeLearning.Shared.Infrastructure.Adapters.Outbound.Security;

/// <summary>
/// Sample authentication: validates the shared <c>authtoken</c> header against <see cref="AuthOptions.ExpectedToken"/>.
/// Replace with JWT, API keys, or identity-provider integration in production services.
/// </summary>
public sealed class AuthTokenAuthenticationService(
    IHttpContextAccessor httpContextAccessor,
    IOptions<AuthOptions> authOptions) : IAuthenticationService
{
    public Task EnsureAuthenticatedAsync(CancellationToken cancellationToken = default)
    {
        AuthOptions options = authOptions.Value;
        if (!options.AuthTokenEnabled)
        {
            return Task.CompletedTask;
        }

        HttpContext? httpContext = httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            throw new HttpError(
                HttpStatusCode.Unauthorized,
                "missing_http_context",
                "Authentication requires an active HTTP request.");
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

        return Task.CompletedTask;
    }
}