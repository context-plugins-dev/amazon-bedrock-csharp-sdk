namespace AmazonBedrock.Requests.ImportedModels;

/// <summary>
/// The inputs of the DeleteImportedModel operation.
/// </summary>
public sealed record DeleteImportedModelRequest
{
    /// <summary>
    /// Name of the imported model to delete.
    /// </summary>
    public required string ModelIdentifier { get; init; }
}
