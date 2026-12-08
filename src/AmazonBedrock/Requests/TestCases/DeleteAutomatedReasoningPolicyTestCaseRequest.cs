using System;

namespace AmazonBedrock.Requests.TestCases;

/// <summary>
/// The inputs of the DeleteAutomatedReasoningPolicyTestCase operation.
/// </summary>
public sealed record DeleteAutomatedReasoningPolicyTestCaseRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy that contains the test.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the test to delete.
    /// </summary>
    public required string TestCaseId { get; init; }

    /// <summary>
    /// The timestamp when the test was last updated. This is used as a concurrency token to prevent conflicting modifications.
    /// </summary>
    public required DateTimeOffset UpdatedAt { get; init; }
}
