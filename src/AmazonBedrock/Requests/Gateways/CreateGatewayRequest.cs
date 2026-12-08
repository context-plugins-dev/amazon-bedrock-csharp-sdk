using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Gateways;

/// <summary>
/// The inputs of the CreateGateway operation.
/// </summary>
public sealed record CreateGatewayRequest
{
    public GatewaysRequest? Body { get; init; }
}
