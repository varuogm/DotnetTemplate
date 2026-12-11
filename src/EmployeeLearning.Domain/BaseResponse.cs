using System.Diagnostics;
using System.Text.Json.Serialization;

namespace EmployeeLearning.Shared.Domain;

public class BaseResponse
{
    public string? TraceId { get; set; }

    public BaseResponse() => TraceId = Activity.Current?.TraceId.ToString();

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ResponseStatus? ResponseStatus { get; set; }
}

public sealed class ResponseStatus
{
    public string ErrorCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public sealed class EmptyResponse : BaseResponse;