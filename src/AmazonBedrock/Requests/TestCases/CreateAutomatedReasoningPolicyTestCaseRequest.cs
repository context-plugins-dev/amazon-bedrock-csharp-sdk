using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.TestCases;

/// <summary>
/// The inputs of the CreateAutomatedReasoningPolicyTestCase operation.
/// </summary>
public sealed record CreateAutomatedReasoningPolicyTestCaseRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy for which to create the test.
    /// </summary>
    public required string PolicyArn { get; init; }

    public AutomatedReasoningPoliciesTestCasesRequest? Body { get; init; }
}
