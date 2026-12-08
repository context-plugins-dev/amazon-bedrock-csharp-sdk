namespace AmazonBedrock.Requests.Endpoints;

/// <summary>
/// The inputs of the DeleteHarnessEndpoint operation.
/// </summary>
public sealed record DeleteHarnessEndpointRequest
{
    /// <summary>
    /// The ID of the harness that the endpoint belongs to.
    /// </summary>
    public required string HarnessId { get; init; }

    /// <summary>
    /// The name of the endpoint to delete.
    /// </summary>
    public required string EndpointName { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier to ensure idempotency of the request.
    /// </summary>
    public string? ClientToken { get; init; }
}
