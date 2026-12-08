namespace AmazonBedrock.Requests.AutomatedReasoningPolicies;

/// <summary>
/// The inputs of the GetAutomatedReasoningPolicy operation.
/// </summary>
public sealed record GetAutomatedReasoningPolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy to retrieve. Can be either the unversioned ARN for the draft policy or an ARN for a specific policy version.
    /// </summary>
    public required string PolicyArn { get; init; }
}
