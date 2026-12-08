using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Registries;

/// <summary>
/// The inputs of the CreateRegistry operation.
/// </summary>
public sealed record CreateRegistryRequest
{
    public RegistriesRequest? Body { get; init; }
}
