namespace EmployeeLearning.Shared.Infrastructure.Configuration.Auth;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    /// <summary>HTTP header name for the legacy auth token (sample uses <c>authtoken</c>).</summary>
    public string AuthTokenHeaderName { get; init; } = "authtoken";

    /// <summary>Expected token value for local learning (replace in real environments).</summary>
    public string ExpectedToken { get; init; } = string.Empty;

    public bool AuthTokenEnabled { get; init; } = true;
}