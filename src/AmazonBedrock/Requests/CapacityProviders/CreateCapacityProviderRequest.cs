using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.CapacityProviders;

/// <summary>
/// The inputs of the CreateCapacityProvider operation.
/// </summary>
public sealed record CreateCapacityProviderRequest
{
    public CapacityProvidersRequest? Body { get; init; }
}
