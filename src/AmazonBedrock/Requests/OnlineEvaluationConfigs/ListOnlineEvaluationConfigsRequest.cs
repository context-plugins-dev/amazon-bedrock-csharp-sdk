namespace AmazonBedrock.Requests.OnlineEvaluationConfigs;

/// <summary>
/// The inputs of the ListOnlineEvaluationConfigs operation.
/// </summary>
public sealed record ListOnlineEvaluationConfigsRequest
{
    /// <summary>
    /// The pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of online evaluation configurations to return in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
