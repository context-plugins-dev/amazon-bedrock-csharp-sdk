namespace AmazonBedrock.Requests.Targets;

/// <summary>
/// The inputs of the GetGatewayTarget operation.
/// </summary>
public sealed record GetGatewayTargetRequest
{
    /// <summary>
    /// The identifier of the gateway that contains the target.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the target to retrieve.
    /// </summary>
    public required string TargetId { get; init; }
}
