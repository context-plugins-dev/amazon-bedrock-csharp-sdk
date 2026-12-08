namespace AmazonBedrock.Requests.Evaluators;

/// <summary>
/// The inputs of the ListEvaluators operation.
/// </summary>
public sealed record ListEvaluatorsRequest
{
    /// <summary>
    /// The pagination token from a previous request to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of evaluators to return in a single response.
    /// </summary>
    public int? MaxResults { get; init; }
}
