using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.RuntimeEndpoints;

/// <summary>
/// The inputs of the CreateAgentRuntimeEndpoint operation.
/// </summary>
public sealed record CreateAgentRuntimeEndpointRequest
{
    /// <summary>
    /// The unique identifier of the AgentCore Runtime to create an endpoint for.
    /// </summary>
    public required string AgentRuntimeId { get; init; }

    public RuntimesRuntimeEndpointsRequest? Body { get; init; }
}
