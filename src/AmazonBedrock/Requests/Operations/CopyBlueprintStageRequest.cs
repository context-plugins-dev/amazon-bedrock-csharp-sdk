using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the CopyBlueprintStage operation.
/// </summary>
public sealed record CopyBlueprintStageRequest
{
    /// <summary>
    /// Blueprint to be copied
    /// </summary>
    public required string BlueprintArn { get; init; }

    public BlueprintsCopyStageRequest? Body { get; init; }
}
