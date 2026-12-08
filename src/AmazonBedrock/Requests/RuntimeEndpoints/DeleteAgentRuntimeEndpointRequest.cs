namespace AmazonBedrock.Requests.RuntimeEndpoints;

/// <summary>
/// The inputs of the DeleteAgentRuntimeEndpoint operation.
/// </summary>
public sealed record DeleteAgentRuntimeEndpointRequest
{
    /// <summary>
    /// The unique identifier of the AgentCore Runtime associated with the endpoint.
    /// </summary>
    public required string AgentRuntimeId { get; init; }

    /// <summary>
    /// The name of the AgentCore Runtime endpoint to delete.
    /// </summary>
    public required string EndpointName { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }
}
