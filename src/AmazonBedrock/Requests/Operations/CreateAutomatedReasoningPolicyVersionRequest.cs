using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the CreateAutomatedReasoningPolicyVersion operation.
/// </summary>
public sealed record CreateAutomatedReasoningPolicyVersionRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy for which to create a version.
    /// </summary>
    public required string PolicyArn { get; init; }

    public AutomatedReasoningPoliciesVersionsRequest? Body { get; init; }
}
