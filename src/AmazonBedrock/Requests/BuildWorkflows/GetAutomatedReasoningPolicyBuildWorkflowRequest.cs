namespace AmazonBedrock.Requests.BuildWorkflows;

/// <summary>
/// The inputs of the GetAutomatedReasoningPolicyBuildWorkflow operation.
/// </summary>
public sealed record GetAutomatedReasoningPolicyBuildWorkflowRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy whose build workflow you want to retrieve.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the build workflow to retrieve.
    /// </summary>
    public required string BuildWorkflowId { get; init; }
}
