namespace AmazonBedrock.Requests.MarketplaceModel;

/// <summary>
/// The inputs of the ListMarketplaceModelEndpoints operation.
/// </summary>
public sealed record ListMarketplaceModelEndpointsRequest
{
    /// <summary>
    /// The maximum number of results to return in a single call. If more results are available, the operation returns a NextToken value.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. You receive this token from a previous ListMarketplaceModelEndpoints call.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// If specified, only endpoints for the given model source identifier are returned.
    /// </summary>
    public string? ModelSourceIdentifier { get; init; }
}
