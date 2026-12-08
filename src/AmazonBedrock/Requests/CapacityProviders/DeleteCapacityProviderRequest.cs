namespace AmazonBedrock.Requests.CapacityProviders;

/// <summary>
/// The inputs of the DeleteCapacityProvider operation.
/// </summary>
public sealed record DeleteCapacityProviderRequest
{
    /// <summary>
    /// The unique identifier of the capacity provider to delete.
    /// </summary>
    public required string CapacityProviderId { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    public string? ClientToken { get; init; }
}
