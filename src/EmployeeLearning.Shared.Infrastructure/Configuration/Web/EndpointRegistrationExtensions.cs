using System.Reflection;
using EmployeeLearning.Shared.Contracts.Bus;
using EmployeeLearning.Shared.Contracts.Common;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Contracts.Ports.Inbound.HttpMethods;
using EmployeeLearning.Shared.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeLearning.Shared.Infrastructure.Configuration.Web;

public static class EndpointRegistrationExtensions
{
    private static readonly Type[] Markers = [typeof(IGetRequest), typeof(IPostRequest), typeof(IDeleteRequest)];

    public static WebApplication MapEndpoints(this WebApplication app, Assembly applicationAssembly)
    {
        IEnumerable<Type> requestTypes = applicationAssembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false })
            .Where(t => Markers.Any(m => m.IsAssignableFrom(t)))
            .Where(t => t.GetInterfaces().Any(i =>
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IHttpRequest<>)));

        foreach (Type requestType in requestTypes)
        {
            object instance = Activator.CreateInstance(requestType)
                ?? throw new InvalidOperationException($"Cannot create {requestType.Name}");
            string route = ApiRoutePrefix.Apply(GetRoute(instance, requestType));
            ParameterSource source = GetParameterSource(instance, requestType);
            Type marker = Markers.First(m => m.IsAssignableFrom(requestType));
            Type responseType = requestType.GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IHttpRequest<>))
                .GetGenericArguments()[0];
            Register(app, marker, requestType, responseType, route, source);
        }

        return app;
    }

    private static void Register(
        WebApplication app,
        Type marker,
        Type requestType,
        Type responseType,
        string route,
        ParameterSource source)
    {
        var method = typeof(EndpointRegistrationExtensions)
            .GetMethod(nameof(RegisterCore), BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(requestType, responseType);
        method.Invoke(null, [app, marker, route, source]);
    }

    private static void RegisterCore<TRequest, TResponse>(
        WebApplication app,
        Type marker,
        string route,
        ParameterSource source)
        where TRequest : class, IHttpRequest<TResponse>, new()
    {
        if (marker == typeof(IGetRequest))
        {
            if (source == ParameterSource.Path)
            {
                app.MapGet(route, async (CancellationToken token, IRequestBus bus, [AsParameters] TRequest request) =>
                    await bus.Send<TRequest, TResponse>(request, token));
            }
            else
            {
                app.MapGet(route, async (CancellationToken token, IRequestBus bus, HttpRequest httpRequest) =>
                {
                    TRequest request = QueryRequestBinder.Bind<TRequest>(httpRequest);
                    return await bus.Send<TRequest, TResponse>(request, token);
                });
            }

            return;
        }

        if (marker == typeof(IPostRequest))
        {
            app.MapPost(route, async (CancellationToken token, IRequestBus bus, [FromBody] TRequest request) =>
                await bus.Send<TRequest, TResponse>(request, token));
            return;
        }

        if (marker == typeof(IDeleteRequest))
        {
            app.MapDelete(route, async (CancellationToken token, IRequestBus bus, [AsParameters] TRequest request) =>
                await bus.Send<TRequest, TResponse>(request, token));
        }
    }

    private static string GetRoute(object instance, Type requestType) =>
        requestType.GetProperty("Route")!.GetValue(instance) as string
        ?? throw new InvalidOperationException("Route is required");

    private static ParameterSource GetParameterSource(object instance, Type requestType) =>
        requestType.GetProperty("ParameterSource")!.GetValue(instance) is ParameterSource ps
            ? ps
            : throw new InvalidOperationException("ParameterSource is required");
}