namespace AmazonBedrock.Requests.Blueprints;

/// <summary>
/// The inputs of the DeleteBlueprint operation.
/// </summary>
public sealed record DeleteBlueprintRequest
{
    /// <summary>
    /// ARN generated at the server side when a Blueprint is created
    /// </summary>
    public required string BlueprintArn { get; init; }

    /// <summary>
    /// Optional field to delete a specific Blueprint version
    /// </summary>
    public string? BlueprintVersion { get; init; }
}
