namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListAutomatedReasoningPolicyTestResults operation.
/// </summary>
public sealed record ListAutomatedReasoningPolicyTestResultsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy whose test results you want to list.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the build workflow whose test results you want to list.
    /// </summary>
    public required string BuildWorkflowId { get; init; }

    /// <summary>
    /// A pagination token from a previous request to continue listing test results from where the previous request left off.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of test results to return in a single response. Valid range is 1-100.
    /// </summary>
    public int? MaxResults { get; init; }
}
