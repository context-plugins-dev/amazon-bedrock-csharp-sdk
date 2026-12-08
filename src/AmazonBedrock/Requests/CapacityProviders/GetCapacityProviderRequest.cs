namespace AmazonBedrock.Requests.CapacityProviders;

/// <summary>
/// The inputs of the GetCapacityProvider operation.
/// </summary>
public sealed record GetCapacityProviderRequest
{
    /// <summary>
    /// The unique identifier of the capacity provider.
    /// </summary>
    public required string CapacityProviderId { get; init; }
}
