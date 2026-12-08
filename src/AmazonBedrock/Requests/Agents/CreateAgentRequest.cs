using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agents;

/// <summary>
/// The inputs of the CreateAgent operation.
/// </summary>
public sealed record CreateAgentRequest
{
    public AgentsRequest? Body { get; init; }
}
