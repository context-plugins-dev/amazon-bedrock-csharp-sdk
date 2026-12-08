namespace AmazonBedrock.Requests.Sessions;

/// <summary>
/// The inputs of the DeleteCapacityProviderSession operation.
/// </summary>
public sealed record DeleteCapacityProviderSessionRequest
{
    /// <summary>
    /// The unique identifier of the capacity provider associated with the session.
    /// </summary>
    public required string CapacityProviderId { get; init; }

    /// <summary>
    /// The unique identifier of the capacity provider session to delete.
    /// </summary>
    public required string SessionId { get; init; }
}
