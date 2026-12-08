namespace AmazonBedrock.Requests.RuntimeEndpoints;

/// <summary>
/// The inputs of the GetAgentRuntimeEndpoint operation.
/// </summary>
public sealed record GetAgentRuntimeEndpointRequest
{
    /// <summary>
    /// The unique identifier of the AgentCore Runtime associated with the endpoint.
    /// </summary>
    public required string AgentRuntimeId { get; init; }

    /// <summary>
    /// The name of the AgentCore Runtime endpoint to retrieve.
    /// </summary>
    public required string EndpointName { get; init; }
}
