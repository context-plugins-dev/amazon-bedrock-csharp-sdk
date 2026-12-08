namespace AmazonBedrock.Requests.Flows;

/// <summary>
/// The inputs of the PrepareFlow operation.
/// </summary>
public sealed record PrepareFlowRequest
{
    /// <summary>
    /// The unique identifier of the flow.
    /// </summary>
    public required string FlowIdentifier { get; init; }
}
