using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the SynchronizeGatewayTargets operation.
/// </summary>
public sealed record SynchronizeGatewayTargetsRequest
{
    /// <summary>
    /// The gateway Identifier.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    public GatewaysSynchronizeTargetsRequest? Body { get; init; }
}
