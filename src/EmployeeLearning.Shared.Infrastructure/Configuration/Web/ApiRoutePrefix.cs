namespace EmployeeLearning.Shared.Infrastructure.Configuration.Web;

public static class ApiRoutePrefix
{
    public const string Default = "/api/v1";

    public static string Apply(string route)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(route);
        if (!route.StartsWith('/'))
        {
            route = $"/{route}";
        }

        return $"{Default}{route}";
    }
}