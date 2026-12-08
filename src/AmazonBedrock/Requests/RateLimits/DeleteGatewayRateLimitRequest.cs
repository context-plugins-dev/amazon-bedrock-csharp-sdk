namespace AmazonBedrock.Requests.RateLimits;

/// <summary>
/// The inputs of the DeleteGatewayRateLimit operation.
/// </summary>
public sealed record DeleteGatewayRateLimitRequest
{
    /// <summary>
    /// The unique identifier of the gateway.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the rate limit to delete.
    /// </summary>
    public required string RateLimitId { get; init; }
}
