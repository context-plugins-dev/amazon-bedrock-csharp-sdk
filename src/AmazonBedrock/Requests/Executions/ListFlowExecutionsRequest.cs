namespace AmazonBedrock.Requests.Executions;

/// <summary>
/// The inputs of the ListFlowExecutions operation.
/// </summary>
public sealed record ListFlowExecutionsRequest
{
    /// <summary>
    /// The unique identifier of the flow to list executions for.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the flow alias to list executions for.
    /// </summary>
    public string? FlowAliasIdentifier { get; init; }

    /// <summary>
    /// The maximum number of flow executions to return in a single response. If more executions exist than the specified maxResults value, a token is included in the response so that the remaining results can be retrieved.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next set of results. This value is returned in the response if more results are available.
    /// </summary>
    public string? NextToken { get; init; }
}
