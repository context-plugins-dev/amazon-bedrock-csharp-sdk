namespace AmazonBedrock.Requests.Endpoints;

/// <summary>
/// The inputs of the GetHarnessEndpoint operation.
/// </summary>
public sealed record GetHarnessEndpointRequest
{
    /// <summary>
    /// The ID of the harness that the endpoint belongs to.
    /// </summary>
    public required string HarnessId { get; init; }

    /// <summary>
    /// The name of the endpoint to retrieve.
    /// </summary>
    public required string EndpointName { get; init; }
}
