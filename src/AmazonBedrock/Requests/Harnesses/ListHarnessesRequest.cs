namespace AmazonBedrock.Requests.Harnesses;

/// <summary>
/// The inputs of the ListHarnesses operation.
/// </summary>
public sealed record ListHarnessesRequest
{
    /// <summary>
    /// The maximum number of results to return in a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
