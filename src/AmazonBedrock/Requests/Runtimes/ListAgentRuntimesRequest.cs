namespace AmazonBedrock.Requests.Runtimes;

/// <summary>
/// The inputs of the ListAgentRuntimes operation.
/// </summary>
public sealed record ListAgentRuntimesRequest
{
    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }
}
