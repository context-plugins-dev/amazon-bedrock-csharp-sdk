using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the StartAutomatedReasoningPolicyTestWorkflow operation.
/// </summary>
public sealed record StartAutomatedReasoningPolicyTestWorkflowRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy to test.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The build workflow identifier. The build workflow must show a COMPLETED status before running tests.
    /// </summary>
    public required string BuildWorkflowId { get; init; }

    public AutomatedReasoningPoliciesBuildWorkflowsTestWorkflowsRequest? Body { get; init; }
}
