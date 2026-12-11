using System.Net;

namespace EmployeeLearning.Shared.Domain;

public sealed class HttpError(HttpStatusCode statusCode, string code, string message) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;

    public string Code { get; } = code;
}