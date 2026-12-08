using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Targets;

/// <summary>
/// The inputs of the CreateGatewayTarget operation.
/// </summary>
public sealed record CreateGatewayTargetRequest
{
    /// <summary>
    /// The identifier of the gateway to create a target for.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    public GatewaysTargetsRequest? Body { get; init; }
}
