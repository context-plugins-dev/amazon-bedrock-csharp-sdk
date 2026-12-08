using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Blueprints;

/// <summary>
/// The inputs of the CreateBlueprint operation.
/// </summary>
public sealed record CreateBlueprintRequest
{
    public BlueprintsRequest? Body { get; init; }
}
