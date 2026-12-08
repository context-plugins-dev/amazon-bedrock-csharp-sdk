namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetAutomatedReasoningPolicyAnnotations operation.
/// </summary>
public sealed record GetAutomatedReasoningPolicyAnnotationsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy whose annotations you want to retrieve.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the build workflow whose annotations you want to retrieve.
    /// </summary>
    public required string BuildWorkflowId { get; init; }
}
