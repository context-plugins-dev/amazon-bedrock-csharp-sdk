namespace AmazonBedrock.Requests.Gateways;

/// <summary>
/// The inputs of the DeleteGateway operation.
/// </summary>
public sealed record DeleteGatewayRequest
{
    /// <summary>
    /// The identifier of the gateway to delete.
    /// </summary>
    public required string GatewayIdentifier { get; init; }
}
