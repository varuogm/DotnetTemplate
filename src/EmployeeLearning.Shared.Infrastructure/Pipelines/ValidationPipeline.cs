using System.Net;
using EmployeeLearning.Shared.Contracts.Ports.Inbound;
using EmployeeLearning.Shared.Domain;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace EmployeeLearning.Shared.Infrastructure.Pipelines;

public sealed class ValidationPipeline<TRequest, TResponse>(
    ILogger<ValidationPipeline<TRequest, TResponse>> logger,
    IEnumerable<IValidator<TRequest>> validators) : IRequestPipeline<TRequest, TResponse>
    where TResponse : class, new()
{
    public async Task<TResponse> Invoke(TRequest request, Func<Task<TResponse>> next)
    {
        IValidator<TRequest>[] list = validators.ToArray();
        if (list.Length == 0)
        {
            return await next();
        }

        try
        {
            foreach (IValidator<TRequest> validator in list)
            {
                await validator.ValidateAndThrowAsync(request);
            }
        }
        catch (ValidationException ex)
        {
            logger.LogWarning("Validation failed for {Request}: {Message}", typeof(TRequest).Name, ex.Message);
            throw new HttpError(HttpStatusCode.BadRequest, "validation_error", ex.Message);
        }

        return await next();
    }
}