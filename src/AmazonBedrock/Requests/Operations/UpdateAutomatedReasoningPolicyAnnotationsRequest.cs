using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAutomatedReasoningPolicyAnnotations operation.
/// </summary>
public sealed record UpdateAutomatedReasoningPolicyAnnotationsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy whose annotations you want to update.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the build workflow whose annotations you want to update.
    /// </summary>
    public required string BuildWorkflowId { get; init; }

    public AutomatedReasoningPoliciesBuildWorkflowsAnnotationsRequest? Body { get; init; }
}
