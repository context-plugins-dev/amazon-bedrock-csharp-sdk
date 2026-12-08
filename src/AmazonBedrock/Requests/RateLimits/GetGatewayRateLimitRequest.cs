namespace AmazonBedrock.Requests.RateLimits;

/// <summary>
/// The inputs of the GetGatewayRateLimit operation.
/// </summary>
public sealed record GetGatewayRateLimitRequest
{
    /// <summary>
    /// The unique identifier of the gateway.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the rate limit to retrieve.
    /// </summary>
    public required string RateLimitId { get; init; }
}
