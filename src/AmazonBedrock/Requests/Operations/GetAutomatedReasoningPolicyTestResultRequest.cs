namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetAutomatedReasoningPolicyTestResult operation.
/// </summary>
public sealed record GetAutomatedReasoningPolicyTestResultRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The build workflow identifier. The build workflow must display a COMPLETED status to get results.
    /// </summary>
    public required string BuildWorkflowId { get; init; }

    /// <summary>
    /// The unique identifier of the test for which to retrieve results.
    /// </summary>
    public required string TestCaseId { get; init; }
}
