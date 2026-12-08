namespace AmazonBedrock.Requests.Targets;

/// <summary>
/// The inputs of the DeleteGatewayTarget operation.
/// </summary>
public sealed record DeleteGatewayTargetRequest
{
    /// <summary>
    /// The unique identifier of the gateway associated with the target.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the gateway target to delete.
    /// </summary>
    public required string TargetId { get; init; }
}
