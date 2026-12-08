using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.CapacityProviders;

/// <summary>
/// The inputs of the UpdateCapacityProvider operation.
/// </summary>
public sealed record UpdateCapacityProviderRequest
{
    /// <summary>
    /// The unique identifier of the capacity provider to update.
    /// </summary>
    public required string CapacityProviderId { get; init; }

    public CapacityProvidersRequestUpdateCapacityProvider? Body { get; init; }
}
