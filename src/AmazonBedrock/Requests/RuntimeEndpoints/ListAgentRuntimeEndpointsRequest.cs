namespace AmazonBedrock.Requests.RuntimeEndpoints;

/// <summary>
/// The inputs of the ListAgentRuntimeEndpoints operation.
/// </summary>
public sealed record ListAgentRuntimeEndpointsRequest
{
    /// <summary>
    /// The unique identifier of the AgentCore Runtime to list endpoints for.
    /// </summary>
    public required string AgentRuntimeId { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
