namespace AmazonBedrock.Requests.ImportedModels;

/// <summary>
/// The inputs of the GetImportedModel operation.
/// </summary>
public sealed record GetImportedModelRequest
{
    /// <summary>
    /// Name or Amazon Resource Name (ARN) of the imported model.
    /// </summary>
    public required string ModelIdentifier { get; init; }
}
