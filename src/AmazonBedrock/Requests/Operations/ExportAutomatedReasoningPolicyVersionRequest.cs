namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ExportAutomatedReasoningPolicyVersion operation.
/// </summary>
public sealed record ExportAutomatedReasoningPolicyVersionRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy to export. Can be either the unversioned ARN for the draft policy or a versioned ARN for a specific policy version.
    /// </summary>
    public required string PolicyArn { get; init; }
}
