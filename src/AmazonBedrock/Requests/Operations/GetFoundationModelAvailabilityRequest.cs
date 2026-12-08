namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetFoundationModelAvailability operation.
/// </summary>
public sealed record GetFoundationModelAvailabilityRequest
{
    /// <summary>
    /// The model Id of the foundation model.
    /// </summary>
    public required string ModelId { get; init; }
}
