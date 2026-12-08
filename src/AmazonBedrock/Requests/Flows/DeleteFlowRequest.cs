namespace AmazonBedrock.Requests.Flows;

/// <summary>
/// The inputs of the DeleteFlow operation.
/// </summary>
public sealed record DeleteFlowRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }

    /// <summary>
    /// By default, this value is false and deletion is stopped if the resource is in use. If you set it to true, the resource will be deleted even if the resource is in use.
    /// </summary>
    public bool? SkipResourceInUseCheck { get; init; }
}
