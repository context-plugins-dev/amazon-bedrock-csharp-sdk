namespace AmazonBedrock.Requests.FoundationModels;

/// <summary>
/// The inputs of the GetFoundationModel operation.
/// </summary>
public sealed record GetFoundationModelRequest
{
    /// <summary>
    /// The model identifier.
    /// </summary>
    public required string ModelIdentifier { get; init; }
}
