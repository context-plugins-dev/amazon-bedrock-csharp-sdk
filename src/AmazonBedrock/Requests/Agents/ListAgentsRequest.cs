using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Agents;

/// <summary>
/// The inputs of the ListAgents operation.
/// </summary>
public sealed record ListAgentsRequest
{
    public AgentsRequestListAgents? Body { get; init; }
}
