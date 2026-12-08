namespace AmazonBedrock.Requests.BuildWorkflows;

/// <summary>
/// The inputs of the ListAutomatedReasoningPolicyBuildWorkflows operation.
/// </summary>
public sealed record ListAutomatedReasoningPolicyBuildWorkflowsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy whose build workflows you want to list.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// A pagination token from a previous request to continue listing build workflows from where the previous request left off.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of build workflows to return in a single response. Valid range is 1-100.
    /// </summary>
    public int? MaxResults { get; init; }
}
