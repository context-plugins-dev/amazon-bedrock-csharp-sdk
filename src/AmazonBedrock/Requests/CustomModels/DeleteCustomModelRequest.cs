namespace AmazonBedrock.Requests.CustomModels;

/// <summary>
/// The inputs of the DeleteCustomModel operation.
/// </summary>
public sealed record DeleteCustomModelRequest
{
    /// <summary>
    /// Name of the model to delete.
    /// </summary>
    public required string ModelIdentifier { get; init; }
}
