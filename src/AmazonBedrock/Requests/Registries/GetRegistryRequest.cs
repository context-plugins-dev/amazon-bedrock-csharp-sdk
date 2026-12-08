namespace AmazonBedrock.Requests.Registries;

/// <summary>
/// The inputs of the GetRegistry operation.
/// </summary>
public sealed record GetRegistryRequest
{
    /// <summary>
    /// The identifier of the registry to retrieve. You can specify either the Amazon Resource Name (ARN) or the ID of the registry.
    /// </summary>
    public required string RegistryId { get; init; }
}
