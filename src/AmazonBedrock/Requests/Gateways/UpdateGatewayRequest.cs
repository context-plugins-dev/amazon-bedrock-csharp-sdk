using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Gateways;

/// <summary>
/// The inputs of the UpdateGateway operation.
/// </summary>
public sealed record UpdateGatewayRequest
{
    /// <summary>
    /// The identifier of the gateway to update.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    public GatewaysRequestUpdateGateway? Body { get; init; }
}
