namespace AmazonBedrock.Requests.Runtimes;

/// <summary>
/// The inputs of the DeleteAgentRuntime operation.
/// </summary>
public sealed record DeleteAgentRuntimeRequest
{
    /// <summary>
    /// The unique identifier of the AgentCore Runtime to delete.
    /// </summary>
    public required string AgentRuntimeId { get; init; }

    /// <summary>
    /// The version of the AgentCore Runtime to delete. When you provide this value, only that version is deleted. When you omit it, the entire AgentCore Runtime and all of its versions are deleted.
    /// </summary>
    public string? Version { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the operation completes no more than one time. If this token matches a previous request, the service ignores the request but does not return an error.
    /// </summary>
    public string? ClientToken { get; init; }
}
