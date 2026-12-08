using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.RateLimits;

/// <summary>
/// The inputs of the CreateGatewayRateLimit operation.
/// </summary>
public sealed record CreateGatewayRateLimitRequest
{
    /// <summary>
    /// The unique identifier of the gateway to create the rate limit for.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    public GatewaysRateLimitsRequest? Body { get; init; }
}
