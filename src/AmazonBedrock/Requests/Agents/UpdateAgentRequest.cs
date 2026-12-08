using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agents;

/// <summary>
/// The inputs of the UpdateAgent operation.
/// </summary>
public sealed record UpdateAgentRequest
{
    /// <summary>
    /// The unique identifier of the agent.
    /// </summary>
    public required string AgentId { get; init; }

    public AgentsRequestUpdateAgent? Body { get; init; }
}
