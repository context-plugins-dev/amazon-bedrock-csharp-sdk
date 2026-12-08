using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Memories;

/// <summary>
/// The inputs of the GetAgentMemory operation.
/// </summary>
public sealed record GetAgentMemoryRequest
{
    /// <summary>
    /// The unique identifier of the agent to which the alias belongs.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The unique identifier of an alias of an agent.
    /// </summary>
    public required string AgentAliasId { get; init; }

    /// <summary>
    /// The type of memory.
    /// </summary>
    public required MemoryType MemoryType { get; init; }

    /// <summary>
    /// The unique identifier of the memory.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// If the total number of results is greater than the maxItems value provided in the request, enter the token returned in the nextToken field in the response in this field to return the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of items to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxItems { get; init; }
}
