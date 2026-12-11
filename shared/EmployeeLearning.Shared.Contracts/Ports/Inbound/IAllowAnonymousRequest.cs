namespace EmployeeLearning.Shared.Contracts.Ports.Inbound;

/// <summary>
/// Marker for requests that skip authentication and authorization bus pipelines.
/// </summary>
public interface IAllowAnonymousRequest;