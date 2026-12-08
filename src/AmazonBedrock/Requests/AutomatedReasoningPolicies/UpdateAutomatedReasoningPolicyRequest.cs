using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.AutomatedReasoningPolicies;

/// <summary>
/// The inputs of the UpdateAutomatedReasoningPolicy operation.
/// </summary>
public sealed record UpdateAutomatedReasoningPolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy to update. This must be the ARN of a draft policy.
    /// </summary>
    public required string PolicyArn { get; init; }

    public AutomatedReasoningPoliciesRequestUpdateAutomatedReasoningPolicy? Body { get; init; }
}
