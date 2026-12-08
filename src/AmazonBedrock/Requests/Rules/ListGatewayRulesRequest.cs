namespace AmazonBedrock.Requests.Rules;

/// <summary>
/// The inputs of the ListGatewayRules operation.
/// </summary>
public sealed record ListGatewayRulesRequest
{
    /// <summary>
    /// The identifier of the gateway to list rules for.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response. If the total number of results is greater than this value, use the token returned in the response in the nextToken field when making another request to return the next batch of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token from a previous request.
    /// </summary>
    public string? NextToken { get; init; }
}
