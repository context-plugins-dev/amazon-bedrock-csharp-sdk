namespace AmazonBedrock.Requests.Registries;

/// <summary>
/// The inputs of the DeleteRegistry operation.
/// </summary>
public sealed record DeleteRegistryRequest
{
    /// <summary>
    /// The identifier of the registry to delete. You can specify either the Amazon Resource Name (ARN) or the ID of the registry.
    /// </summary>
    public required string RegistryId { get; init; }
}
