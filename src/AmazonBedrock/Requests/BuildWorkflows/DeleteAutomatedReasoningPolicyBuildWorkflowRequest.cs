using System;

namespace AmazonBedrock.Requests.BuildWorkflows;

/// <summary>
/// The inputs of the DeleteAutomatedReasoningPolicyBuildWorkflow operation.
/// </summary>
public sealed record DeleteAutomatedReasoningPolicyBuildWorkflowRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy whose build workflow you want to delete.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the build workflow to delete.
    /// </summary>
    public required string BuildWorkflowId { get; init; }

    /// <summary>
    /// The timestamp when the build workflow was last updated. This is used for optimistic concurrency control to prevent accidental deletion of workflows that have been modified.
    /// </summary>
    public required DateTimeOffset UpdatedAt { get; init; }
}
