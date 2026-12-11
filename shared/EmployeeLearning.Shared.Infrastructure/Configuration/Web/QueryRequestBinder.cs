using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace EmployeeLearning.Shared.Infrastructure.Configuration.Web;

internal static class QueryRequestBinder
{
    private static readonly HashSet<string> Metadata = new(StringComparer.Ordinal)
    {
        "Route", "ParameterSource", "PossibleResponseCodes",
    };

    public static TRequest Bind<TRequest>(HttpRequest httpRequest)
        where TRequest : new()
    {
        var request = new TRequest();
        foreach (PropertyInfo property in typeof(TRequest).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (Metadata.Contains(property.Name) || property.SetMethod is null)
            {
                continue;
            }

            if (!TryGetValue(httpRequest, property.Name, out string? raw) || raw is null)
            {
                continue;
            }

            object? converted = Convert.ChangeType(raw, property.PropertyType, CultureInfo.InvariantCulture);
            property.SetValue(request, converted);
        }

        return request;
    }

    private static bool TryGetValue(HttpRequest request, string name, out string? raw)
    {
        if (request.RouteValues.TryGetValue(name, out object? routeVal) && routeVal is not null)
        {
            raw = Convert.ToString(routeVal, CultureInfo.InvariantCulture);
            return !string.IsNullOrEmpty(raw);
        }

        string camel = char.ToLowerInvariant(name[0]) + name[1..];
        if (request.RouteValues.TryGetValue(camel, out routeVal) && routeVal is not null)
        {
            raw = Convert.ToString(routeVal, CultureInfo.InvariantCulture);
            return !string.IsNullOrEmpty(raw);
        }

        if (request.Query.TryGetValue(name, out var q) && !string.IsNullOrEmpty(q))
        {
            raw = q.ToString();
            return true;
        }

        raw = null;
        return false;
    }
}