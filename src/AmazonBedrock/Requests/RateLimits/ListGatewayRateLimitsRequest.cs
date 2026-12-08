namespace AmazonBedrock.Requests.RateLimits;

/// <summary>
/// The inputs of the ListGatewayRateLimits operation.
/// </summary>
public sealed record ListGatewayRateLimitsRequest
{
    /// <summary>
    /// The unique identifier of the gateway.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token to use to retrieve the next page of results. Use the value returned in a previous ListGatewayRateLimits response.
    /// </summary>
    public string? NextToken { get; init; }
}
