namespace AmazonBedrock.Requests.TestCases;

/// <summary>
/// The inputs of the GetAutomatedReasoningPolicyTestCase operation.
/// </summary>
public sealed record GetAutomatedReasoningPolicyTestCaseRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy that contains the test.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the test to retrieve.
    /// </summary>
    public required string TestCaseId { get; init; }
}
