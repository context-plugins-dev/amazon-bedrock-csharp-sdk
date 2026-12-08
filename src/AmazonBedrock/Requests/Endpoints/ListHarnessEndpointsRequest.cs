namespace AmazonBedrock.Requests.Endpoints;

/// <summary>
/// The inputs of the ListHarnessEndpoints operation.
/// </summary>
public sealed record ListHarnessEndpointsRequest
{
    /// <summary>
    /// The ID of the harness whose endpoints are listed.
    /// </summary>
    public required string HarnessId { get; init; }

    /// <summary>
    /// The maximum number of results to return in a single call.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results.
    /// </summary>
    public string? NextToken { get; init; }
}
