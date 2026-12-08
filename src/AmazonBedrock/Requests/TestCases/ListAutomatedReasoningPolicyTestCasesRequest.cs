namespace AmazonBedrock.Requests.TestCases;

/// <summary>
/// The inputs of the ListAutomatedReasoningPolicyTestCases operation.
/// </summary>
public sealed record ListAutomatedReasoningPolicyTestCasesRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy for which to list tests.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of tests to return in a single call.
    /// </summary>
    public int? MaxResults { get; init; }
}
