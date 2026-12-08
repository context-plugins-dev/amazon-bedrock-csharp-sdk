namespace AmazonBedrock.Requests.Memories;

/// <summary>
/// The inputs of the DeleteAgentMemory operation.
/// </summary>
public sealed record DeleteAgentMemoryRequest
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
    /// The unique identifier of the memory.
    /// </summary>
    public string? MemoryId { get; init; }

    /// <summary>
    /// The unique session identifier of the memory.
    /// </summary>
    public string? SessionId { get; init; }
}
