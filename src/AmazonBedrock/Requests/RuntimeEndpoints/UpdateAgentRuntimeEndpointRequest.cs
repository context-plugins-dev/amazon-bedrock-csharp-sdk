using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.RuntimeEndpoints;

/// <summary>
/// The inputs of the UpdateAgentRuntimeEndpoint operation.
/// </summary>
public sealed record UpdateAgentRuntimeEndpointRequest
{
    /// <summary>
    /// The unique identifier of the AgentCore Runtime associated with the endpoint.
    /// </summary>
    public required string AgentRuntimeId { get; init; }

    /// <summary>
    /// The name of the AgentCore Runtime endpoint to update.
    /// </summary>
    public required string EndpointName { get; init; }

    public RuntimesRuntimeEndpointsRequestUpdateAgentRuntimeEndpoint? Body { get; init; }
}
