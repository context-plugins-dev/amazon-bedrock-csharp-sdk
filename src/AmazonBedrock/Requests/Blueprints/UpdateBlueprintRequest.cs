using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Blueprints;

/// <summary>
/// The inputs of the UpdateBlueprint operation.
/// </summary>
public sealed record UpdateBlueprintRequest
{
    /// <summary>
    /// ARN generated at the server side when a Blueprint is created
    /// </summary>
    public required string BlueprintArn { get; init; }

    public BlueprintsRequestUpdateBlueprint? Body { get; init; }
}
