namespace AmazonBedrock.Requests.Agents;

/// <summary>
/// The inputs of the DeleteAgent operation.
/// </summary>
public sealed record DeleteAgentRequest
{
    /// <summary>
    /// The unique identifier of the agent to delete.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// By default, this value is false and deletion is stopped if the resource is in use. If you set it to true, the resource will be deleted even if the resource is in use.
    /// </summary>
    public bool? SkipResourceInUseCheck { get; init; }
}
