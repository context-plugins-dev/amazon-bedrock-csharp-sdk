using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the CreateBlueprintVersion operation.
/// </summary>
public sealed record CreateBlueprintVersionRequest
{
    /// <summary>
    /// ARN generated at the server side when a Blueprint is created
    /// </summary>
    public required string BlueprintArn { get; init; }

    public BlueprintsVersionsRequest? Body { get; init; }
}
