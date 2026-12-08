using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Registries;

/// <summary>
/// The inputs of the UpdateRegistry operation.
/// </summary>
public sealed record UpdateRegistryRequest
{
    /// <summary>
    /// The identifier of the registry to update. You can specify either the Amazon Resource Name (ARN) or the ID of the registry.
    /// </summary>
    public required string RegistryId { get; init; }

    public RegistriesRequestUpdateRegistry? Body { get; init; }
}
