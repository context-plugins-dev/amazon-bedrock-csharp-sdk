using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Targets;

/// <summary>
/// The inputs of the UpdateGatewayTarget operation.
/// </summary>
public sealed record UpdateGatewayTargetRequest
{
    /// <summary>
    /// The unique identifier of the gateway associated with the target.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the gateway target to update.
    /// </summary>
    public required string TargetId { get; init; }

    public GatewaysTargetsRequestUpdateGatewayTarget? Body { get; init; }
}
