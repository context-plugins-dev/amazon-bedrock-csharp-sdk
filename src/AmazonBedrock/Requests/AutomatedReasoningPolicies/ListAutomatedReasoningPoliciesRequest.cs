namespace AmazonBedrock.Requests.AutomatedReasoningPolicies;

/// <summary>
/// The inputs of the ListAutomatedReasoningPolicies operation.
/// </summary>
public sealed record ListAutomatedReasoningPoliciesRequest
{
    /// <summary>
    /// Optional filter to list only the policy versions with the specified Amazon Resource Name (ARN). If not provided, the DRAFT versions for all policies are listed.
    /// </summary>
    public string? PolicyArn { get; init; }

    /// <summary>
    /// The pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of policies to return in a single call.
    /// </summary>
    public int? MaxResults { get; init; }
}
