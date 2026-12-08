namespace AmazonBedrock.Requests.Actiongroups;

/// <summary>
/// The inputs of the DeleteAgentActionGroup operation.
/// </summary>
public sealed record DeleteAgentActionGroupRequest
{
    /// <summary>
    /// The unique identifier of the agent that the action group belongs to.
    /// </summary>
    public required string AgentId { get; init; }

    /// <summary>
    /// The version of the agent that the action group belongs to.
    /// </summary>
    public required string AgentVersion { get; init; }

    /// <summary>
    /// The unique identifier of the action group to delete.
    /// </summary>
    public required string ActionGroupId { get; init; }

    /// <summary>
    /// By default, this value is false and deletion is stopped if the resource is in use. If you set it to true, the resource will be deleted even if the resource is in use.
    /// </summary>
    public bool? SkipResourceInUseCheck { get; init; }
}
