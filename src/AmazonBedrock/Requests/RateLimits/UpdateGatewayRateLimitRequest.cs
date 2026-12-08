using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.RateLimits;

/// <summary>
/// The inputs of the UpdateGatewayRateLimit operation.
/// </summary>
public sealed record UpdateGatewayRateLimitRequest
{
    /// <summary>
    /// The unique identifier of the gateway.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the rate limit to update.
    /// </summary>
    public required string RateLimitId { get; init; }

    public GatewaysRateLimitsRequestUpdateGatewayRateLimit? Body { get; init; }
}
