using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Blueprints;

/// <summary>
/// The inputs of the ListBlueprints operation.
/// </summary>
public sealed record ListBlueprintsRequest
{
    public BlueprintsRequestListBlueprints? Body { get; init; }
}
