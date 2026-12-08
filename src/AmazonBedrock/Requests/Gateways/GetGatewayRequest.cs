namespace AmazonBedrock.Requests.Gateways;

/// <summary>
/// The inputs of the GetGateway operation.
/// </summary>
public sealed record GetGatewayRequest
{
    /// <summary>
    /// The identifier of the gateway to retrieve.
    /// </summary>
    public required string GatewayIdentifier { get; init; }
}
