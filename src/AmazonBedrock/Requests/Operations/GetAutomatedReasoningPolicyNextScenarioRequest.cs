namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetAutomatedReasoningPolicyNextScenario operation.
/// </summary>
public sealed record GetAutomatedReasoningPolicyNextScenarioRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy for which you want to get the next test scenario.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the build workflow associated with the test scenarios.
    /// </summary>
    public required string BuildWorkflowId { get; init; }
}
