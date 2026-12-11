using System.Text.Json;
using EmployeeLearning.Shared.Domain;
using Microsoft.AspNetCore.Http;

namespace EmployeeLearning.Shared.Infrastructure.Middleware;

public sealed class HttpErrorMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (HttpError ex)
        {
            context.Response.StatusCode = (int)ex.StatusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                code = ex.Code,
                msg = ex.Message,
            }));
        }
    }
}