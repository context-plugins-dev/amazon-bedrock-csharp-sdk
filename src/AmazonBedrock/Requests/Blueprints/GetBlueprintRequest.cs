using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Blueprints;

/// <summary>
/// The inputs of the GetBlueprint operation.
/// </summary>
public sealed record GetBlueprintRequest
{
    /// <summary>
    /// ARN generated at the server side when a Blueprint is created
    /// </summary>
    public required string BlueprintArn { get; init; }

    public BlueprintsRequestGetBlueprint? Body { get; init; }
}
