using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.TestCases;

/// <summary>
/// The inputs of the UpdateAutomatedReasoningPolicyTestCase operation.
/// </summary>
public sealed record UpdateAutomatedReasoningPolicyTestCaseRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy that contains the test.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the test to update.
    /// </summary>
    public required string TestCaseId { get; init; }

    public AutomatedReasoningPoliciesTestCasesRequestUpdateAutomatedReasoningPolicyTestCase? Body { get; init; }
}
