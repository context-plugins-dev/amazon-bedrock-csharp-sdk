namespace AmazonBedrock.Requests.AutomatedReasoningPolicies;

/// <summary>
/// The inputs of the DeleteAutomatedReasoningPolicy operation.
/// </summary>
public sealed record DeleteAutomatedReasoningPolicyRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy to delete.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// Specifies whether to force delete the automated reasoning policy even if it has active resources. When false, Amazon Bedrock validates if all artifacts have been deleted (e.g. policy version, test case, test result) for a policy before deletion. When true, Amazon Bedrock will delete the policy and all its artifacts without validation. Default is false.
    /// </summary>
    public bool? Force { get; init; }
}
