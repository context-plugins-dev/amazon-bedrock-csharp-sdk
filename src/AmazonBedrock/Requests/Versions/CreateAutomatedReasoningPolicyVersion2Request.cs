using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the CreateAutomatedReasoningPolicyVersion2 operation.
/// </summary>
public sealed record CreateAutomatedReasoningPolicyVersion2Request
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy for which to create a version.
    /// </summary>
    public required string PolicyArn { get; init; }

    public AutomatedReasoningPoliciesVersionsRequest? Body { get; init; }
}
