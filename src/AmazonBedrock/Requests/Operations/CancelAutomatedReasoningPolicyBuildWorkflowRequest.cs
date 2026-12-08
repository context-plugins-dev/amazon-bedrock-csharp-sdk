namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the CancelAutomatedReasoningPolicyBuildWorkflow operation.
/// </summary>
public sealed record CancelAutomatedReasoningPolicyBuildWorkflowRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy whose build workflow you want to cancel.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the build workflow to cancel. You can get this ID from the StartAutomatedReasoningPolicyBuildWorkflow response or by listing build workflows.
    /// </summary>
    public required string BuildWorkflowId { get; init; }
}
