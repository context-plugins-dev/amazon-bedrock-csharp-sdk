namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the DeleteFlowVersion operation.
/// </summary>
public sealed record DeleteFlowVersionRequest
{
    /// <summary>
    /// The unique identifier of the flow whose version that you want to delete
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// The version of the flow that you want to delete.
    /// </summary>
    public required string FlowVersion { get; init; }

    /// <summary>
    /// By default, this value is false and deletion is stopped if the resource is in use. If you set it to true, the resource will be deleted even if the resource is in use.
    /// </summary>
    public bool? SkipResourceInUseCheck { get; init; }
}
