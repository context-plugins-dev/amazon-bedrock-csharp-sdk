using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.RateLimits;

/// <summary>
/// The inputs of the BatchPutGatewayRateLimits operation.
/// </summary>
public sealed record BatchPutGatewayRateLimitsRequest
{
    /// <summary>
    /// The unique identifier of the gateway.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    public GatewaysRateLimitsBatchRequest? Body { get; init; }
}
