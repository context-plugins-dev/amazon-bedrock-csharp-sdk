namespace AmazonBedrock.Requests.Actiongroups;

/// <summary>
/// The inputs of the GetAgentActionGroup operation.
/// </summary>
public sealed record GetAgentActionGroupRequest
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
    /// The unique identifier of the action group for which to get information.
    /// </summary>
    public required string ActionGroupId { get; init; }
}
