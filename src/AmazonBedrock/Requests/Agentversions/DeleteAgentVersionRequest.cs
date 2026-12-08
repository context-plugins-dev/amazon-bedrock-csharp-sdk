namespace AmazonBedrock.Requests.Agentversions;

/// <summary>
/// The inputs of the DeleteAgentVersion operation.
/// </summary>
public sealed record DeleteAgentVersionRequest
{
    /// <summary>
    /// The unique identifier of the agent that the version belongs to.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent to delete.
    /// </summary>
    public required string AgentVersion { get; init; }

    /// <summary>
    /// By default, this value is false and deletion is stopped if the resource is in use. If you set it to true, the resource will be deleted even if the resource is in use.
    /// </summary>
    public bool? SkipResourceInUseCheck { get; init; }
}
